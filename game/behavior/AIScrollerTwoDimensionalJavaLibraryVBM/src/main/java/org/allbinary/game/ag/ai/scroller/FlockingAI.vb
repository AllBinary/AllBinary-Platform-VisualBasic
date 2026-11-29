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

    Public Class FlockingAI
        Inherits BasicAI
        Public f_allowedDistance As Integer
    

        Public Sub New(ByVal hashtable As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput As GameInput)
            MyBase.New(ownerLayerInterface, gameInput)
        
        Dim allowedDistance As Object = CObj(hashtable.[get](BasePatrolAI.f_MAX_DISTANCE))
        Me.f_allowedDistance = JR.intValue(allowedDistance)
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager As AllBinaryLayerManager)
        Dim maxDistance As Integer = 0
        Dim farAllbinaryLayer As AllBinaryLayer = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        Dim groupLayerManagerListener As GroupLayerManagerListener = GroupLayerManagerListener.getInstance()
        Dim list As BasicArrayList = groupLayerManagerListener.getList(BasicGroupFactory.getInstance().f_ENEMY)
        Dim size As Integer = list.size()
        Dim allBinaryLayer As AllBinaryLayer = Nothing
        Dim ownerLayerInterface As AllBinaryLayer = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            allBinaryLayer = CType(list.[get](index), AllBinaryLayer)
            If allBinaryLayer.[getType]() <> WeaponLayer.getStaticType() Then
                Dim distance As Integer = Me.getXYDistance(allBinaryLayer)
                If distance > maxDistance Then
                    maxDistance = distance
                    farAllbinaryLayer = allBinaryLayer
                    If distance > Me.f_allowedDistance Then
                        GoTo jbreak1
                    End If
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If maxDistance > Me.f_allowedDistance Then
            If Not JR.same(farAllbinaryLayer, AllBinaryLayer.f_NULL_ALLBINARY_LAYER) Then
                ownerLayerInterface = Me.getOwnerLayerInterface()
                If farAllbinaryLayer.getXP() < ownerLayerInterface.getXP() Then
                    Me.processKeyAI(Canvas.f_LEFT)
                ElseIf farAllbinaryLayer.getXP() > ownerLayerInterface.getXP() Then
                    Me.processKeyAI(Canvas.f_RIGHT)
                ElseIf farAllbinaryLayer.getYP() > ownerLayerInterface.getYP() Then
                    Me.processKeyAI(Canvas.f_UP)
                ElseIf farAllbinaryLayer.getYP() < ownerLayerInterface.getYP() Then
                    Me.processKeyAI(Canvas.f_DOWN)
                End If
            End If
        End If
        End Sub
    

        Public Overloads Function getXYDistance(ByVal allBinaryLayer As AllBinaryLayer) As Integer
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim xTotalDistance As Integer = (allBinaryLayer.getXP() + allBinaryLayer.getHalfWidth()) - (ownerLayerInterface.getXP() + ownerLayerInterface.getHalfWidth())
        Dim yTotalDistance As Integer = (allBinaryLayer.getYP() + allBinaryLayer.getHalfHeight()) - (ownerLayerInterface.getYP() + ownerLayerInterface.getHalfHeight())
        Dim mathUtil As MathUtil = MathUtil.getInstance()
        Dim totalDistance As Integer = mathUtil.abs(xTotalDistance) + mathUtil.abs(yTotalDistance)
        Return totalDistance
        End Function
    End Class

End Namespace

