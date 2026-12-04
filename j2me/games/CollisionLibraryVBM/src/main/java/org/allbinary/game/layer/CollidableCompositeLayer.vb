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

    Public Class CollidableCompositeLayer
        Inherits AllBinaryGameLayer
        Implements CollidableInterfaceCompositeInterface
        Public f_collidableInferface As CollidableBaseBehavior
        Public Shared f_NULL_COLLIDABLE_COMPOSITE_LAYER As Object

        Shared Sub New()
            CollidableCompositeLayer.f_NULL_COLLIDABLE_COMPOSITE_LAYER = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_CollidableCompositeLayer()
            Me.f_collidableInferface = CollidableNeverCollideBehaviorFactory.getInstance().createBehavior()
        End Sub
    

        Public Shared Overloads Function getNullInstance() As CollidableCompositeLayer
        If JR.same(CollidableCompositeLayer.f_NULL_COLLIDABLE_COMPOSITE_LAYER, NullUtil.getInstance().f_NULL_OBJECT) Then
            CollidableCompositeLayer.f_NULL_COLLIDABLE_COMPOSITE_LAYER = New CollidableCompositeLayer(StringUtil.getInstance().f_EMPTY_STRING, RectangleFactory.f_SINGLETON, ViewPositionBase.f_NULL_VIEW_POSITION, CollidableNeverCollideBehaviorFactory.getInstance())
        End If
        Return CType(CollidableCompositeLayer.f_NULL_COLLIDABLE_COMPOSITE_LAYER, CollidableCompositeLayer)
        End Function
    

        Public Sub New(ByVal name As String, ByVal layerInfo As Rectangle, ByVal viewPosition As ViewPositionBase, ByVal collidableBaseBehaviorFactory_ As CollidableBaseBehaviorFactory)
            MyBase.New(name, layerInfo, viewPosition)
            Me.jfields_CollidableCompositeLayer()
        
        If Not JR.same(collidableBaseBehaviorFactory_, CollidableNeverCollideBehaviorFactory.getInstance()) Then
            Me.setCollidableInferface(collidableBaseBehaviorFactory_.createBehavior())
        End If
        End Sub
    

        Public Overridable Overloads Function getArtificialIntelligenceInterface() As ArtificialIntelligenceInterface
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        Return ArtificialIntelligence.getInstance()
        End Function
    

        Public Overridable Overloads Function getCollidableInferface() As CollidableBaseBehavior
        Return Me.f_collidableInferface
        End Function
    

        Public Overridable Overloads Sub setCollidableInferface(ByVal collidableInferface As CollidableBaseBehavior)
        Me.f_collidableInferface = collidableInferface
        End Sub
    

        Public Overloads Overrides Function implmentsCollidableInterface() As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Sub toStringAppend(ByVal stringBuffer As StringMaker)
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        MyBase.toStringAppend(stringBuffer)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(JR.toString(Me.getCollidableInferface()))
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Me.toStringAppend(stringBuffer)
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_CollidableInterfaceCompositeInterface_getCollidableInferface_1() As CollidableBaseBehavior Implements CollidableInterfaceCompositeInterface.getCollidableInferface
            Return Me.getCollidableInferface()
        End Function
    End Class

End Namespace

