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

    Public Class InputAutomationServiceConsumer
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_osgiServiceUtil As OSGIServiceUtil
        Public f_registryName As String
        Public f_bundleContext As BundleContext
        Public f_osgiServiceVisitorInterface As OSGIServiceVisitorInterface

        Private Sub jfields_InputAutomationServiceConsumer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_osgiServiceUtil = OSGIServiceUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal registryName As String, ByVal bundleContext_ As BundleContext, ByVal osgiServiceVisitorInterface_ As OSGIServiceVisitorInterface)
            Me.jfields_InputAutomationServiceConsumer()
        Me.setRegistryName(registryName)
        Me.setBundleContext(bundleContext_)
        Me.setOsgiServiceVisitorInterface(osgiServiceVisitorInterface_)
        End Sub
    

        Public Overridable Overloads Sub process()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
        Dim vector As BasicArrayList = Me.f_osgiServiceUtil.getServicesObjectVector(Me.getBundleContext(), Me.getServiceReferences())
        Me.f_logUtil.putF("Processing " & JR.str(vector.size()) & " Services", Me, Me.f_commonStrings.f_PROCESS)
        Dim size As Integer = vector.size()
        Dim osgiServiceInterface_ As OSGIServiceInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            osgiServiceInterface_ = CType(vector.[get](index), OSGIServiceInterface)
            If Not (Me.getOsgiServiceVisitorInterface().visit(osgiServiceInterface_)) Then
                Throw JR.toThrow(New JException("Unable to process service: " & JR.str(osgiServiceInterface_)))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function getServiceReferences() As ServiceReference()
        Return Me.getBundleContext().getServiceReferences(Me.getRegistryName(), Nothing)
        End Function
    

        Public Overridable Overloads Function getBundleContext() As BundleContext
        Return Me.f_bundleContext
        End Function
    

        Public Overridable Overloads Sub setBundleContext(ByVal aBundleContext As BundleContext)
        Me.f_bundleContext = aBundleContext
        End Sub
    

        Public Overridable Overloads Function getRegistryName() As String
        Return Me.f_registryName
        End Function
    

        Public Overridable Overloads Sub setRegistryName(ByVal registryName As String)
        Me.f_registryName = registryName
        End Sub
    

        Public Overridable Overloads Function getOsgiServiceVisitorInterface() As OSGIServiceVisitorInterface
        Return Me.f_osgiServiceVisitorInterface
        End Function
    

        Public Overridable Overloads Sub setOsgiServiceVisitorInterface(ByVal osgiServiceVisitorInterface_ As OSGIServiceVisitorInterface)
        Me.f_osgiServiceVisitorInterface = osgiServiceVisitorInterface_
        End Sub
    End Class

End Namespace

