<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="About.aspx.vb" Inherits="EmailAgentInterface_Panels.About" MasterPageFile="~/Supervisor_Panel/SuperMasterPage.Master"%>
<%@ MasterType VirtualPath="~/Supervisor_Panel/SuperMasterPage.Master" %>



<asp:Content ID="contentPageContent" ContentPlaceHolderID="cphPageContent" Runat="Server">
    <!-- Include Font Awesome for icons -->
    <link href="../css/font-awesome/4.5.0/css/font-awesome.css" rel="stylesheet" />


<div class="bg-light py-5" style="min-height: 100vh; font-family: 'Segoe UI', sans-serif;">

    <div class="container-fluid px-5">
        <div class="card shadow-lg border-0 rounded-4">
            <div class="card-body p-5">
                <div class="row">
                    <!-- Text Content -->
                    <div class="col-lg-8">
                        <h2 class="mb-4 text-primary">
                            <i class="fas fa-envelope-open-text me-2"></i>eAgent Project
                        </h2>

                        <p>
                            <strong>OneView eAgent</strong> is a flexible multi-user communication solution designed to streamline email and social media interactions within teams.
                            It provides a comprehensive and standardized approach to handling customer communications.
                        </p>

                        <ul class="list-unstyled">
    <li class="mb-3">
        <i class="fas fa-inbox text-secondary me-2"></i>
        <strong>Shared Inbox:</strong> Centralized management for team emails.
    </li>
    <li class="mb-3">
        <i class="fas fa-users text-secondary me-2"></i>
        <strong>Workgroup Interface:</strong> Seamless collaboration between team members.
    </li>
    <li class="mb-3">
        <i class="fas fa-hashtag text-secondary me-2"></i>
        <strong>Case Tagging:</strong> Assign case numbers to conversations for tracking.
    </li>
    <li class="mb-3">
        <i class="fas fa-random text-secondary me-2"></i>
        <strong>Round-Robin Assignment:</strong> Auto-distributes cases evenly to agents.
    </li>
    <li class="mb-3">
        <i class="fas fa-comments text-secondary me-2"></i>
        <strong>Social Platform Support:</strong> Handles messages from WhatsApp, Twitter, Facebook, and more.
    </li>
    <li class="mb-3">
        <i class="fas fa-flag text-secondary me-2"></i>
        <strong>Status Management:</strong> Set work codes, flags, and escalations.
    </li>
</ul>


                        <p>
                            With eAgent, teams can collaborate efficiently, respond to inquiries faster, and ensure customer satisfaction across all digital communication channels.
                        </p>
                    </div>

                    
                </div>
            </div>
        </div>
    </div>
</div>


</asp:Content>

