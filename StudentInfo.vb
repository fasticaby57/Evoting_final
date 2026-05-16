' Student information class
Public Class StudentInfo
    Public Property StudentID As Integer
    Public Property QRCode As String
    Public Property StudentNumber As String
    Public Property FullName As String
    Public Property GradeLevel As String
    Public Property YearLevel As String        ' New: Year / Year_Level (keeps both GradeLevel and YearLevel if needed)
    Public Property StudentLRN As String       ' New: Student_LRN
    Public Property Department As String
    Public Property HasVoted As Boolean
End Class

' Candidate information class
Public Class CandidateInfo
    Public Property CandidateID As Integer
    Public Property PositionID As Integer
    Public Property CandidateName As String
    Public Property PartyList As String
    Public Property GradeLevel As String
    Public Property Motto As String       ' ✅ NEW
    Public Property Honors As String      ' ✅ NEW
    Public Property PhotoBlob As Byte()   ' ✅ NEW (replac
End Class

' Position information class
Public Class PositionInfo
    Public Property PositionID As Integer
    Public Property PositionName As String
    Public Property DisplayOrder As Integer
    Public Property Department As String
    Public Property MaxVotes As Integer = 1        ' ✅ ADD THIS LINE
    Public Property IsOptional As Boolean = False  ' ✅ ADD THIS LINE
    Public Property Candidates As New List(Of CandidateInfo)
End Class

' Vote information class
Public Class VoteInfo
    Public Property QRCode As String
    Public Property CandidateID As Integer
    Public Property Timestamp As DateTime
End Class