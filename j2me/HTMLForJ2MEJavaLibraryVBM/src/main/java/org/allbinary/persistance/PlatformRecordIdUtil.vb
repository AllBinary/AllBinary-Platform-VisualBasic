' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class PlatformRecordIdUtil
        Public f_PLATFORM_SHORT_NAME As String
        Public Shared f_instance As PlatformRecordIdUtil

        Shared Sub New()
            PlatformRecordIdUtil.f_instance = New PlatformRecordIdUtil()
        End Sub

        Public Sub New()
            Me.jfields_PlatformRecordIdUtil()
        End Sub

        Private Sub jfields_PlatformRecordIdUtil()
            Me.f_PLATFORM_SHORT_NAME = "HTML"
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformRecordIdUtil
        Return PlatformRecordIdUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getRecordId(ByVal abeClientInformation As AbeClientInformationInterface, ByVal baseRecordId As String) As String
        Return JR.toString(New StringMaker().append(abeClientInformation.toShortString()).append(CommonSeps.getInstance().f_UNDERSCORE).append(Me.f_PLATFORM_SHORT_NAME).append(baseRecordId))
        End Function
    End Class

End Namespace

