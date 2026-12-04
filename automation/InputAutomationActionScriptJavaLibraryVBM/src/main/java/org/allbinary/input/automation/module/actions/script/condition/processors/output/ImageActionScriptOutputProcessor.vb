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

    Public Class ImageActionScriptOutputProcessor
        Public f_logUtil As LogUtil

        Private Sub jfields_ImageActionScriptOutputProcessor()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageActionScriptOutputProcessor()
        End Sub
    

        Public Shared Overloads Sub process(ByVal imageActionScriptOutputInterface_ As ImageActionScriptOutputInterface, ByVal frame As Object)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF("Start - Processing at: " & JR.str(JR.toString(imageActionScriptOutputInterface_)), "ImageActionScriptOutputProcessor", commonStrings_.f_PROCESS)
        Dim imageTypes_ As ImageTypes = imageActionScriptOutputInterface_.getImageTypes()
        Dim vector As BasicArrayList = imageTypes_.getVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim imageType As InputImageType = CType(vector.[get](index), InputImageType)
            Dim imageIOInterface_ As ImageIOInterface = InputImageIOInterfaceFactory.getInstance(imageType)
            imageIOInterface_.save(frame)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

