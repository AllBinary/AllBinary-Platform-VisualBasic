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

    Public Class NullRecordFilter
        Implements RecordFilter
        Public Shared f_NULL_RECORD_FILTER As NullRecordFilter

        Shared Sub New()
            NullRecordFilter.f_NULL_RECORD_FILTER = New NullRecordFilter()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function matches(ByVal candidate As SByte()) As Boolean
        Return True
        End Function

        Private Function jimpl_RecordFilter_matches_1(ByVal jp0 As SByte()) As Boolean Implements RecordFilter.matches
            Return Me.matches(jp0)
        End Function
    End Class

End Namespace

