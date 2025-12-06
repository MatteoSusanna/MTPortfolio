namespace MTPortfolio.FileHelper
{
    public static class AttachFileHelper
    {
        public static string GenerateB64(byte[] item)
        {
            if (item != null)
            {
                string b64 = item != null ? Convert.ToBase64String(item) : "";
                return $"data:image/{GetFileExtension(b64)};base64,{b64}";
            }
            else
            {
                return "";
            }
        }

        public static string GetFileExtension(string b64)
        {
            if (string.IsNullOrEmpty(b64)) return null;

            var data = b64.Substring(0, 5);

            switch (data.ToUpper())
            {
                case "IVBOR":
                    return "png";
                case "/9J/4":
                    return "jpg";
                case "AAAAF":
                    return "mp4";
                case "JVBER":
                    return "pdf";
                case "AAABA":
                    return "ico";
                case "UMFYI":
                    return "rar";
                case "E1XYD":
                    return "rtf";
                case "E1PKC":
                    return "txt";
                case "MQOWM":
                    return "77U/M";
                default:
                    return string.Empty;
            }
        }
    }
}
