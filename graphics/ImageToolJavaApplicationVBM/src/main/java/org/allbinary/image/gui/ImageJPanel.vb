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

    Public Class ImageJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_canvasStrings As CanvasStrings
        Public f_isDrawn As Boolean
        Public f_bufferedImage As BufferedImage

        Private Sub jfields_ImageJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_isDrawn = False
        End Sub
    

        Public Sub New(ByVal bufferedImage As BufferedImage)
            Me.jfields_ImageJPanel()
        Me.initComponents()
        Me.f_bufferedImage = bufferedImage
        Me.setSize(Me.f_bufferedImage.getWidth(Nothing), Me.f_bufferedImage.getHeight(Nothing))
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        If Not (Me.f_isDrawn) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_canvasStrings.f_PAINT)
            graphics_.drawImage(Me.f_bufferedImage, 0, 0, Me.f_bufferedImage.getWidth(Nothing), Me.f_bufferedImage.getHeight(Nothing), Nothing)
            Me.f_isDrawn = True
        End If
        End Sub
    

        Public Overloads Sub initComponents()
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 400, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 300, JShort.f_MAX_VALUE))
        End Sub
    End Class

End Namespace

