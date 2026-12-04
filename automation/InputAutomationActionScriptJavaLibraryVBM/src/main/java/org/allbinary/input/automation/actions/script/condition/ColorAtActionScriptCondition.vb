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

    Public Class ColorAtActionScriptCondition
        Inherits BasicProfileActionScriptCondition
        Implements ColorAtActionScriptConditionInterface
        Public f_logUtil As LogUtil
        Public f_colorAtActionScriptConditionJPanel As ColorAtActionScriptConditionJPanel
        Public f_point As Point
        Public f_colorRangeInterface As ColorRangeInterface
        Public Const f_NAME As String = "If Color At"

        Private Sub jfields_ColorAtActionScriptCondition()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_colorRangeInterface = CType(New ColorRange(), ColorRangeInterface)
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(ColorAtActionScriptCondition.f_NAME, node_)
            Me.jfields_ColorAtActionScriptCondition()
        
        Me.f_point = New Point(0, 0)
        Dim actionNode As Node = DomSearchHelper.getNode(ColorAtActionScriptConditionData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_LOCATION_X) = 0 Then
                    Dim locationX As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.f_point.f_x = JInteger.valueOf(locationX)
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_LOCATION_Y) = 0 Then
                    Dim locationY As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.f_point.f_y = JInteger.valueOf(locationY)
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MIN_RED) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMinRed(JInteger.valueOf(string_))
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MAX_RED) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMaxRed(JInteger.valueOf(string_))
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MIN_GREEN) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMinGreen(JInteger.valueOf(string_))
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MAX_GREEN) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMaxGreen(JInteger.valueOf(string_))
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MIN_BLUE) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMinBlue(JInteger.valueOf(string_))
                ElseIf childNode.getNodeName().compareTo(ColorAtActionScriptConditionData.f_MAX_BLUE) = 0 Then
                    Dim string_ As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.getColorRangeInterface().setMaxBlue(JInteger.valueOf(string_))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Color At Action Script Condition Node Null"))
        End If
        Me.init()
        End Sub
    

        Public Sub New()
            MyBase.New(ColorAtActionScriptCondition.f_NAME)
            Me.jfields_ColorAtActionScriptCondition()
        
        Me.f_point = New Point(0, 0)
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.f_colorAtActionScriptConditionJPanel = New ColorAtActionScriptConditionJPanel(Me)
        End Sub
    

        Public Overridable Overloads Function getPoint() As Point
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Sub setPoint(ByVal point_ As Point)
        Me.f_point = point_
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_colorAtActionScriptConditionJPanel.getColorAtActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(ColorAtActionScriptConditionData.f_LOCATION_X, JInteger.toString(Me.getPoint().f_x))
        hashMap.put(ColorAtActionScriptConditionData.f_LOCATION_Y, JInteger.toString(Me.getPoint().f_y))
        hashMap.put(ColorAtActionScriptConditionData.f_MIN_RED, JInteger.toString(Me.getColorRangeInterface().getMinRed()))
        hashMap.put(ColorAtActionScriptConditionData.f_MAX_RED, JInteger.toString(Me.getColorRangeInterface().getMaxRed()))
        hashMap.put(ColorAtActionScriptConditionData.f_MIN_GREEN, JInteger.toString(Me.getColorRangeInterface().getMinGreen()))
        hashMap.put(ColorAtActionScriptConditionData.f_MAX_GREEN, JInteger.toString(Me.getColorRangeInterface().getMaxGreen()))
        hashMap.put(ColorAtActionScriptConditionData.f_MIN_BLUE, JInteger.toString(Me.getColorRangeInterface().getMinBlue()))
        hashMap.put(ColorAtActionScriptConditionData.f_MAX_BLUE, JInteger.toString(Me.getColorRangeInterface().getMaxBlue()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        node_.appendChild(ModDomHelper.createNodeWithValueNodes(document_, ColorAtActionScriptConditionData.f_NAME, Me.toHashMap()))
        Return node_
        End Function
    

        Public Overloads Overrides Function shouldProcess(ByVal frame As Long) As Boolean
        Dim capturedBufferedImageCacheable As BufferedImageFrameCacheable = CType((CType(CapturedBufferedImagesCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](JLong.valueOf(frame)), BufferedImageFrameCacheable)
        Dim bufferedImage As BufferedImage = capturedBufferedImageCacheable.getBufferedImage()
        Dim automaticCacheInterface_ As AutomaticCacheInterface = ColorCacheFactory.getInstance()
        Dim colorInteger As Object = JInteger.valueOf(bufferedImage.getRGB(Me.getPoint().f_x, Me.getPoint().f_y))
        Dim colorCacheable_ As ColorCacheable = CType(automaticCacheInterface_.[get](colorInteger), ColorCacheable)
        Dim color_ As Color = colorCacheable_.getColor()
        If Me.f_colorRangeInterface.isInRange(color_) Then
            Return MyBase.shouldProcess(frame)
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub log()
        Dim message As String = JR.toString(New StringMaker().append("getPoint(): ").append(JR.toString(Me.getPoint())).append(CommonSeps.getInstance().f_NEW_LINE).append(JR.toString(Me.getColorRangeInterface())))
        Me.f_logUtil.putF(message, Me, "log")
        End Sub
    

        Public Overridable Overloads Function getColorRangeInterface() As ColorRangeInterface
        Return Me.f_colorRangeInterface
        End Function
    

        Public Overridable Overloads Sub setColorRangeInterface(ByVal colorRangeInterface_ As ColorRangeInterface)
        Me.f_colorRangeInterface = colorRangeInterface_
        End Sub

        Private Function jimpl_ColorAtActionScriptConditionInterface_getPoint_1() As Point Implements ColorAtActionScriptConditionInterface.getPoint
            Return Me.getPoint()
        End Function

        Private Sub jimpl_ColorAtActionScriptConditionInterface_setPoint_2(ByVal jp0 As Point) Implements ColorAtActionScriptConditionInterface.setPoint
            Me.setPoint(jp0)
        End Sub

        Private Function jimpl_ColorAtActionScriptConditionInterface_getColorRangeInterface_3() As ColorRangeInterface Implements ColorAtActionScriptConditionInterface.getColorRangeInterface
            Return Me.getColorRangeInterface()
        End Function

        Private Sub jimpl_ColorAtActionScriptConditionInterface_setColorRangeInterface_4(ByVal jp0 As ColorRangeInterface) Implements ColorAtActionScriptConditionInterface.setColorRangeInterface
            Me.setColorRangeInterface(jp0)
        End Sub

        Private Sub jimpl_ColorAtActionScriptConditionInterface_log_5() Implements ColorAtActionScriptConditionInterface.log
            Me.log()
        End Sub
    End Class

End Namespace

