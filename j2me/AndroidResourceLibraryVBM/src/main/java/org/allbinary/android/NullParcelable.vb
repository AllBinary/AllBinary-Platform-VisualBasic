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

    Public Class NullParcelable
        Implements Parcelable
        Public Shared f_NULL_PARCELABLE As NullParcelable

        Shared Sub New()
            NullParcelable.f_NULL_PARCELABLE = New NullParcelable()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function describeContents() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub writeToParcel(ByVal dest As Parcel, ByVal flags As Integer)
        End Sub
    End Class

End Namespace

