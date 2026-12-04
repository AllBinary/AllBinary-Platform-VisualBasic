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

    Public Class GeographicMapCellPositionFactory
        Inherits GeographicMapCellPositionBaseFactory
        Public f_logUtil As LogUtil
        Public Shared f_hashtable As ABHashtable

        Shared Sub New()
            GeographicMapCellPositionFactory.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub

        Public Sub New()
            Me.jfields_GeographicMapCellPositionFactory()
        End Sub

        Private Sub jfields_GeographicMapCellPositionFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal geographicMapInterface_ As BasicGeographicMap) As BasicGeographicMapCellPositionFactory
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim geographicMapCellPositionFactoryCanBeNull As Object = GeographicMapCellPositionFactory.f_hashtable.[get](allBinaryTiledLayer_.getDataId())
        If geographicMapCellPositionFactoryCanBeNull Is Nothing Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Creating GeographicMapCellPositionFactory for TileLayer: ").appendint(allBinaryTiledLayer_.getDataId().intValue())), Me, commonStrings_.f_GET_INSTANCE)
            geographicMapCellPositionFactoryCanBeNull = New BasicGeographicMapCellPositionFactory(geographicMapInterface_)
            GeographicMapCellPositionFactory.f_hashtable.put(allBinaryTiledLayer_.getDataId(), geographicMapCellPositionFactoryCanBeNull)
            Return CType(geographicMapCellPositionFactoryCanBeNull, BasicGeographicMapCellPositionFactory)
        Else
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Reusing GeographicMapCellPositionFactory for TileLayer: ").appendint(allBinaryTiledLayer_.getDataId().intValue())), Me, commonStrings_.f_GET_INSTANCE)
            Return CType(geographicMapCellPositionFactoryCanBeNull, BasicGeographicMapCellPositionFactory)
        End If
        End Function
    

        Public Shared Overloads Function getHashtable() As ABHashtable
        Return GeographicMapCellPositionFactory.f_hashtable
        End Function
    End Class

End Namespace

