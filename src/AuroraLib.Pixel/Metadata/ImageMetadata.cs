using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace AuroraLib.Pixel.Metadata
{
    /// <summary>
    /// Represents image metadata. Allows storing and retrieving arbitrary profile information.
    /// </summary>
    public sealed class ImageMetadata
    {
        private const float InchToCm = 2.54f;

        /// <summary>
        /// Pixel density expressed as pixels per inch for X and Y axis, also known as (DPI).
        /// </summary>
        public Vector2 PixelsPerInch
        {
            get => Profiles.TryGetValue(nameof(PixelsPerInch), out var value) && value is Vector2 ppi ? ppi : new Vector2(96);
            set => Set(nameof(PixelsPerInch), value);
        }

        /// <summary>
        /// Pixel density expressed as pixels per centimeter for X and Y axis.
        /// </summary>
        public Vector2 PixelsPerCentimeter
        {
            get => PixelsPerInch / InchToCm;
            set => PixelsPerInch = value * InchToCm;
        }

        /// <summary>
        /// Gamma exponent describing the transfer from linear light to stored pixel values.
        /// </summary>
        public float Gamma
        {
            get => Profiles.TryGetValue(nameof(Gamma), out var value) && value is float g ? g : 1;
            set => Set(nameof(Gamma), value);
        }

        /// <summary>
        /// Defines the RGB color space of the image using CIE XY chromaticity coordinates.
        /// </summary>
        public ColorSpace? ColorSpace
        {
            get => TryGet<ColorSpace>(nameof(ColorSpace));
            set => Set(nameof(ColorSpace), value);
        }

        #region Common text fields
        /// <summary>
        /// Gets or sets the title or name associated with the image.
        /// </summary>
        public string Title
        {
            get
            {
                var title = TryGetText(nameof(Title));
                if (string.IsNullOrEmpty(title))
                    title = TryGetText(nameof(AssetId));
                return title;
            }
            set => SetText(nameof(Title), value);
        }

        /// <summary>
        /// Gets or sets the name of the author or creator of the image.
        /// </summary>
        public string Author
        {
            get => TryGetText(nameof(Author));
            set => SetText(nameof(Author), value);
        }

        /// <summary>
        /// Gets or sets a description or additional notes for the image.
        /// </summary>
        public string Description
        {
            get => TryGetText(nameof(Description));
            set => SetText(nameof(Description), value);
        }

        /// <summary>
        /// Gets or sets the name of the software used to create or encode the image.
        /// </summary>
        public string Software
        {
            get => TryGetText(nameof(Software));
            set => SetText(nameof(Software), value);
        }

        /// <summary>
        /// Gets or sets the unique asset identifier associated with the image.
        /// </summary>
        public ulong AssetId
        {
            get
            {
                ulong.TryParse(TryGetText(nameof(AssetId)), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ulong id);
                return id;
            }

            set => SetText(nameof(AssetId), value == 0 ? string.Empty : value.ToString("x"));
        }

        /// <summary>
        /// Gets or sets the creation date and time of the image.
        /// </summary>
        public DateTimeOffset? CreationTime
        {
            get
            {
                string value = TryGetText(CreationTimeKey);
                if (!string.IsNullOrWhiteSpace(value) && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset result))
                {
                    return result;
                }
                return null;
            }
            set
            {
                if (value.HasValue)
                    SetText(CreationTimeKey, value.Value.ToUniversalTime().ToString("r", CultureInfo.InvariantCulture));
                else
                    Text.Remove(CreationTimeKey);
            }
        }
        private const string CreationTimeKey = "Creation Time";

        /// <summary>
        /// Retrieves the metadata text value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the metadata entry to retrieve.</param>
        /// <returns>The associated text value if found; otherwise, <see cref="string.Empty"/>.</returns>
        public string TryGetText(string key)
            => Text.TryGetValue(key, out string? value) ? value : string.Empty;

        /// <summary>
        /// Sets or removes a metadata text entry for the specified key.
        /// </summary>
        /// <param name="key">The key of the metadata entry to update.</param>
        /// <param name="value">The text value to assign. If <see langword="null"/> or whitespace, the entry is removed.</param>
        public void SetText(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                Text.Remove(key);
            else
                Text[key] = value;
        }

        #endregion

        /// <summary>
        /// Stores arbitrary textual metadata associated with the image.
        /// </summary>
        public Dictionary<string, string> Text
        {
            get
            {
                if (Profiles.TryGetValue(nameof(Text), out var value) && value is Dictionary<string, string> t)
                    return t;

                t = new Dictionary<string, string>();
                Profiles.Add(nameof(Text), t);
                return t;
            }
            set => Set(nameof(Text), value);
        }

        /// <summary>
        /// Sampling parameters describing how the texture should be filtered,
        /// wrapped, and sampled during rendering.
        /// </summary>
        public SamplingInfos? SamplingInfos
        {
            get => TryGet<SamplingInfos>(nameof(SamplingInfos));
            set => Set(nameof(SamplingInfos), value);
        }

        /// <summary>
        /// XMP metadata (XML format).
        /// </summary>
        public byte[]? Xmp
        {
            get => TryGet<byte[]>(nameof(Xmp));
            set => Set(nameof(Xmp), value);
        }

        /// <summary>
        /// Icc metadata (Icc format).
        /// </summary>
        public byte[]? Icc
        {
            get => TryGet<byte[]>(nameof(Icc));
            set => Set(nameof(Icc), value);
        }

        /// <summary>
        /// Exif metadata (Exif format).
        /// </summary>
        public byte[]? Exif
        {
            get => TryGet<byte[]>(nameof(Exif));
            set => Set(nameof(Exif), value);
        }

        /// <summary>
        /// Iptc metadata (Iptc format).
        /// </summary>
        public byte[]? Iptc
        {
            get => TryGet<byte[]>(nameof(Iptc));
            set => Set(nameof(Iptc), value);
        }

        /// <summary>
        /// All metadata profiles entries.
        /// </summary>
        public Dictionary<string, object> Profiles { get; }

        public ImageMetadata()
        {
            Profiles = new Dictionary<string, object>();
            ColorSpace = ColorSpace.sRGB;
        }

        public ImageMetadata(ImageMetadata metadata) : this(metadata.Profiles)
        { }

        public ImageMetadata(IDictionary<string, object> pairs)
            => Profiles = new Dictionary<string, object>(pairs);

        /// <summary>
        /// Tries to get a metadata value by key and cast it to the given type.
        /// </summary>
        public T? TryGet<T>(string key) where T : class
            => Profiles.TryGetValue(key, out var value) && value is T t ? t : null;

        /// <summary>
        /// Sets a metadata value by key.
        /// If the value is null, the key is removed.
        /// </summary>
        public void Set(string key, object? value)
        {
            if (value == null)
                Profiles.Remove(key);
            else
                Profiles[key] = value;
        }

    }
}
