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

    Public Class AllBinaryLayer
        Inherits Layer
        Implements LayerInterface
        Public f_viewPositionEvent As ViewPositionEvent
        Public f_halfWidth As Integer
        Public f_halfHeight As Integer
        Public f_name As String
        Public f_viewPosition As ViewPositionBase
        Public Shared f_NULL_ALLBINARY_LAYER As AllBinaryLayer
        Public Const f_TYPE As String = "Type: "

        Shared Sub New()
            AllBinaryLayer.f_NULL_ALLBINARY_LAYER = New AllBinaryLayer(StringUtil.getInstance().f_EMPTY_STRING, RectangleFactory.f_SINGLETON, ViewPositionBase.f_NULL_VIEW_POSITION)
        End Sub

        Private Sub jfields_AllBinaryLayer()
            Me.f_viewPositionEvent = New ViewPositionEvent(Me)
            Me.f_viewPosition = ViewPositionBase.f_NULL_VIEW_POSITION
        End Sub
    

        Public Sub New(ByVal name As String, ByVal rectangle_ As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(rectangle_.getWidth(), rectangle_.getHeight())
            Me.jfields_AllBinaryLayer()
        
        Dim localName As String = Nothing
        localName = JR.toString(New StringMaker().append(name).append(CommonSeps.getInstance().f_COLON).append(JInteger.toHexString(TsUtil.getInstance().hashCode(Me))))
        Me.f_name = localName
        Dim point As GPoint = rectangle_.getPoint()
        Me.setPosition(point.getX(), point.getY(), point.getZ())
        Me.setHalfWidth((Me.getWidth() >> 1))
        Me.setHalfHeight((Me.getHeight() >> 1))
        Me.f_viewPosition = viewPosition
        Me.f_viewPosition.setAllbinaryLayer(Me)
        End Sub
    

        Public Overloads Overrides Sub setPosition(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        MyBase.setPosition(x, y, z)
        End Sub
    

        Public Overloads Overrides Sub moveDXYZ(ByVal dx As Integer, ByVal dy As Integer, ByVal dz As Integer)
        MyBase.moveDXYZ(dx, dy, dz)
        End Sub
    

        Public Overloads Overrides Function getXP() As Integer
        Return MyBase.getXP()
        End Function
    

        Public Overloads Overrides Function getYP() As Integer
        Return MyBase.getYP()
        End Function
    

        Public Overloads Overrides Function getZP() As Integer
        Return MyBase.getZP()
        End Function
    

        Public Overloads Overrides Function getWidth() As Integer
        Return MyBase.getWidth()
        End Function
    

        Public Overloads Overrides Function getHeight() As Integer
        Return MyBase.getHeight()
        End Function
    

        Public Overloads Overrides Sub setVisible(ByVal visible As Boolean)
        MyBase.setVisible(visible)
        End Sub
    

        Public Overloads Overrides Function isVisible() As Boolean
        Return MyBase.isVisible()
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub onChangeEvent(ByVal layerManagerEvent As ViewPositionEvent)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getX2() As Integer
        Return Me.getXP() + Me.getWidth()
        End Function
    

        Public Overridable Overloads Function getY2() As Integer
        Return Me.getYP() + Me.getHeight()
        End Function
    

        Public Overridable Overloads Function getZ2() As Integer
        Return CInt((Me.getZP() + Me.getDepth()))
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setHalfWidth(ByVal halfWidth As Integer)
        Me.f_halfWidth = halfWidth
        End Sub
    

        Public Overridable Overloads Function getHalfWidth() As Integer
        Return Me.f_halfWidth
        End Function
    

        Public Overridable Overloads Sub setHalfHeight(ByVal halfHeight As Integer)
        Me.f_halfHeight = halfHeight
        End Sub
    

        Public Overridable Overloads Function getHalfHeight() As Integer
        Return Me.f_halfHeight
        End Function
    

        Public Overridable Overloads Function getHalfDepth() As Integer
        Return (CInt(Me.getDepth())) \ 2
        End Function
    

        Public Overridable Overloads Function getViewPosition() As ViewPositionBase
        Return Me.f_viewPosition
        End Function
    

        Public Overridable Overloads Sub setViewPosition(ByVal viewPosition As ViewPositionBase)
        Me.f_viewPosition = viewPosition
        End Sub
    

        Public Overridable Overloads Function getGroupInterface() As Group()
        Return BasicGroupFactory.getInstance().f_NONE_ARRAY
        End Function
    

        Public Overridable Overloads Function implmentsTickableInterface() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function implmentsGameInputInterface() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function implmentsArtificialIntelligenceCompositeInterface() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function implmentsCollidableInterface() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function implementsThreedInterface() As Boolean
        Return OpenGLFeatureUtil.getInstance().isAnyThreed()
        End Function
    

        Public Overridable Overloads Function [getType]() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getMultiPlayerType() As Integer
        Return -1
        End Function
    

        Public Overloads Overrides Sub toStringAppend(ByVal stringBuffer As StringMaker)
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        stringBuffer.append(Me.getName())
        stringBuffer.append(commonSeps_.f_COLON)
        stringBuffer.append(AllBinaryLayer.f_TYPE)
        stringBuffer.appendint(Me.[getType]())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.appendint(Me.getXP())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.appendint(Me.getYP())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.appendint(Me.getZP())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(commonLabels_.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.getWidth())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.getHeight())
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Me.toStringAppend(stringBuffer)
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_LayerInterface_getHeight_1() As Integer Implements LayerInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_LayerInterface_getWidth_2() As Integer Implements LayerInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Function jimpl_LayerInterface_getHalfHeight_3() As Integer Implements LayerInterface.getHalfHeight
            Return Me.getHalfHeight()
        End Function

        Private Function jimpl_LayerInterface_getHalfWidth_4() As Integer Implements LayerInterface.getHalfWidth
            Return Me.getHalfWidth()
        End Function

        Private Function jimpl_LayerInterface_getXP_5() As Integer Implements LayerInterface.getXP
            Return Me.getXP()
        End Function

        Private Function jimpl_LayerInterface_getYP_6() As Integer Implements LayerInterface.getYP
            Return Me.getYP()
        End Function

        Private Function jimpl_LayerInterface_getZP_7() As Integer Implements LayerInterface.getZP
            Return Me.getZP()
        End Function

        Private Function jimpl_LayerInterface_getX2_8() As Integer Implements LayerInterface.getX2
            Return Me.getX2()
        End Function

        Private Function jimpl_LayerInterface_getY2_9() As Integer Implements LayerInterface.getY2
            Return Me.getY2()
        End Function

        Private Function jimpl_LayerInterface_getZ2_10() As Integer Implements LayerInterface.getZ2
            Return Me.getZ2()
        End Function

        Private Function jimpl_LayerInterface_isVisible_11() As Boolean Implements LayerInterface.isVisible
            Return Me.isVisible()
        End Function

        Private Sub jimpl_LayerInterface_moveDXYZ_12(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LayerInterface.moveDXYZ
            Me.moveDXYZ(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_LayerInterface_setVisible_13(ByVal jp0 As Boolean) Implements LayerInterface.setVisible
            Me.setVisible(jp0)
        End Sub

        Private Function jimpl_LayerInterface_implmentsTickableInterface_14() As Boolean Implements LayerInterface.implmentsTickableInterface
            Return Me.implmentsTickableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsCollidableInterface_15() As Boolean Implements LayerInterface.implmentsCollidableInterface
            Return Me.implmentsCollidableInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsGameInputInterface_16() As Boolean Implements LayerInterface.implmentsGameInputInterface
            Return Me.implmentsGameInputInterface()
        End Function

        Private Function jimpl_LayerInterface_implmentsArtificialIntelligenceCompositeInterface_17() As Boolean Implements LayerInterface.implmentsArtificialIntelligenceCompositeInterface
            Return Me.implmentsArtificialIntelligenceCompositeInterface()
        End Function

        Private Function jimpl_LayerInterface_getType_18() As Integer Implements LayerInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Function jimpl_GroupInterfaceCompositeInterface_getGroupInterface_1() As Group() Implements GroupInterfaceCompositeInterface.getGroupInterface
            Return Me.getGroupInterface()
        End Function

        Private Sub jimpl_PositionInterface_setPosition_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements PositionInterface.setPosition
            Me.setPosition(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

