' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class SpecialMessageUtil
        Public Shared f_SINGLETON As SpecialMessageUtil

        Shared Sub New()
            SpecialMessageUtil.f_SINGLETON = New SpecialMessageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As SpecialMessageUtil
        Return SpecialMessageUtil.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function [get]() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Memory.getInfo())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(JR.toString(GameStatisticsFactory.getInstance()))
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(" Option: ")
        If Features.getInstance().isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL_AUTO_SELECT) Then
            stringBuffer.append(OpenGLFeatureFactory.getInstance().f_OPENGL_AUTO_SELECT.getName())
        Else
            stringBuffer.append(OpenGLFeatureFactory.getInstance().f_OPENGL_MINIMUM.getName())
        End If
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

