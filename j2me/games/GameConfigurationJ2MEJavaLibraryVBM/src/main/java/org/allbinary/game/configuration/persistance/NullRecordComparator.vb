' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class NullRecordComparator
        Implements RecordComparator
        Public Shared f_NULL_RECORD_COMPARATOR As NullRecordComparator

        Shared Sub New()
            NullRecordComparator.f_NULL_RECORD_COMPARATOR = New NullRecordComparator()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function compare(ByVal rec1 As SByte(), ByVal rec2 As SByte()) As Integer
        Return 0
        End Function

        Private Function jimpl_RecordComparator_compare_1(ByVal jp0 As SByte(), ByVal jp1 As SByte()) As Integer Implements RecordComparator.compare
            Return Me.compare(jp0, jp1)
        End Function
    End Class

End Namespace

