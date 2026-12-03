namespace quanlynhatrothongminh.DTO
{
    public static class Session
    {
        public static TaiKhoanDTO CurrentUser { get; set; }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}