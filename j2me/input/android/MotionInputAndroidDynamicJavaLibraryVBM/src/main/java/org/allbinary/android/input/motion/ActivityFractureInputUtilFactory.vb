' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2009 AllBinary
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

    Public Class ActivityFractureInputUtilFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ActivityFractureUtil
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        If SDK_VERSION <= 4 Then
            Return ActivityFractureUtilAPI1.getInstance()
        ElseIf SDK_VERSION <= 15 Then
            Return ActivityFractureUtilAPI5.getInstance()
        ElseIf SDK_VERSION <= 16 Then
            Return ActivityFractureUtilAPI16.getInstance()
        Else
            Return ActivityFractureUtilAPI19.getInstance()
        End If
        End Function
    End Class

End Namespace

