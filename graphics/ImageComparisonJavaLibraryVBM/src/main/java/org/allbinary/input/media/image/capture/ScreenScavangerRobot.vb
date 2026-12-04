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

    Public Class ScreenScavangerRobot
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_ScreenScavangerRobot()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ScreenScavangerRobot()
        End Sub
    

        Public Overridable Overloads Function getScreenAsBufferedImages() As BufferedImage()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getScreenAsBufferedImages")
        Dim dimScreenSize As Dimension = Toolkit.getDefaultToolkit().getScreenSize()
        Dim rectScreenSize As Rectangle = New Rectangle(dimScreenSize)
        Dim robotHashtable As ABHashtable = InputRobotFactory.getInstance().[get]()
        Dim bufferedImageArray As BufferedImage() = New BufferedImage((1) - 1) {}
        Dim index As Integer = 0
        Dim inputRobotInterface_ As InputRobotInterface = CType(robotHashtable.[get]("Java Robot"), InputRobotInterface)
        bufferedImageArray(index) = inputRobotInterface_.createScreenCapture(rectScreenSize)
        Me.f_logUtil.putF("Finish", Me, "getScreenAsBufferedImages")
        Return bufferedImageArray
        End Function
    End Class

End Namespace

