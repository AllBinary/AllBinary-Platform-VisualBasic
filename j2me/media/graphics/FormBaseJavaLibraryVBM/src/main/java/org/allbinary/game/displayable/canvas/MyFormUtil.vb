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

    Public Class MyFormUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_popupMenuRectangle As Rectangle
        Public Shared f_instance As MyFormUtil

        Shared Sub New()
            MyFormUtil.f_instance = New MyFormUtil()
        End Sub

        Public Sub New()
            Me.jfields_MyFormUtil()
        End Sub

        Private Sub jfields_MyFormUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_popupMenuRectangle = RectangleFactory.f_SINGLETON
        End Sub
    

        Public Shared Overloads Function getInstance() As MyFormUtil
        Return MyFormUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim features_ As Features = Features.getInstance()
        Dim isOpenGL As Boolean = features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)
        Dim TOTAL_CHAR_WIDTH As Integer = If(SWTJOGLProcessor.getInstance().isJOGL() AndAlso isOpenGL, 2, 3)
        Dim width As Integer = MyFontProcessor.defaultStringWidth(font_, TOTAL_CHAR_WIDTH)
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        If displayInfo.getLastHeight() < 320 Then
            Me.f_popupMenuRectangle = New Rectangle(pointFactory_.createXY(0, 25), width, (font_.getHeight() * 4) + 2)
        Else
            Me.f_popupMenuRectangle = New Rectangle(pointFactory_.createXY(0, displayInfo.getLastHalfHeight() - 70), width, (font_.getHeight() * 5))
        End If
        End Sub
    

        Public Overridable Overloads Function getPopupMenuRectangle() As Rectangle
        Return Me.f_popupMenuRectangle
        End Function
    End Class

End Namespace

