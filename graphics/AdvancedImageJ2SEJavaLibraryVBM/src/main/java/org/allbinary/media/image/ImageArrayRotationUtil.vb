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

    Public Class ImageArrayRotationUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_TOTAL_ANGLE As String
        Public Shared f_instance As ImageArrayRotationUtil

        Shared Sub New()
            ImageArrayRotationUtil.f_instance = New ImageArrayRotationUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageArrayRotationUtil()
        End Sub

        Private Sub jfields_ImageArrayRotationUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_TOTAL_ANGLE = "totalAngle: "
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageArrayRotationUtil
        Return ImageArrayRotationUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal imageProcessorInput_ As ImageProcessorInput, ByVal input As String, ByVal visitor As ImageProcessedVisitor)
        Dim totalAngle As Object = Nothing
        If JR.sameString(input, Me.f_commonStrings.f_UP) Then
            totalAngle = JInteger.valueOf(-90)
        ElseIf JR.sameString(input, Me.f_commonStrings.f_DOWN) Then
            totalAngle = JInteger.valueOf(90)
        Else
            totalAngle = JInteger.valueOf(input)
        End If
        Dim generatedBufferedImage As BufferedImage = Nothing
        Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            Me.f_logUtil.putF(JR.str(Me.f_TOTAL_ANGLE) & JR.str(totalAngle), Me, Me.f_commonStrings.f_RUN)
            generatedBufferedImage = ImageJ2SERotationUtil.getInstance().getRotatedImage(bufferedImageArray(index), JR.intValue(totalAngle))
            visitor.visit(generatedBufferedImage, input, index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

