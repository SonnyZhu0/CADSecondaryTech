namespace CadPlugin.Framework.Core.Validation
{
    public static class ErrorCodes
    {
        public const int Success = 0;
        public const int NullConfig = 1001;
        public const int InvalidConfig = 1002;
        public const int LayerCreationFailed = 1003;
        public const int BlockMissing = 1004;
        public const int AttributeWriteFailed = 1005;
        public const int TransactionFailed = 1006;
        public const int Unknown = 9999;
    }
}
