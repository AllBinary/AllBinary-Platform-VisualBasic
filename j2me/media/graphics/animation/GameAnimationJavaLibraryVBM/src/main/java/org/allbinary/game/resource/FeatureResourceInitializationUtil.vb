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

    Public Class FeatureResourceInitializationUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As FeatureResourceInitializationUtil

        Shared Sub New()
            FeatureResourceInitializationUtil.f_instance = New FeatureResourceInitializationUtil()
        End Sub

        Public Sub New()
            Me.jfields_FeatureResourceInitializationUtil()
        End Sub

        Private Sub jfields_FeatureResourceInitializationUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FeatureResourceInitializationUtil
        Return FeatureResourceInitializationUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub init(ByVal level As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_INIT)
        Dim featuredResourceFactory_ As FeaturedResourceFactory = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance()
        featuredResourceFactory_.init(level)
        FeaturedResourceRelativeRelationshipFactory.getInstance().init(level)
        End Sub
    End Class

End Namespace

