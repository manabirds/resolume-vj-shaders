/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy cantilevered brutalist bulkhead ribs clamp symmetrically along outer flanks, catching sharp orbiting point-light specular sweeps along brushed-metal chamfers and recessed neon slits.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAperture", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.9 },
    { "NAME": "uRibDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSpecularCut", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// 2.5D brutalist extruded height field
float mapSlab(vec2 p, float slam) {
    float side = abs(p.x) - (uAperture + slam);
    if (side < 0.0) return 0.0; // Central aperture strictly empty
    
    float ribY = fract(p.y * uRibDensity) - 0.5;
    float rib = smoothstep(0.42, 0.25, abs(ribY));
    
    // Chamfered metal step
    float slabStep = smoothstep(0.0, 0.15, side) * 0.7 + rib * 0.3;
    return slabStep;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float kick = shapeAudio(uAudioLow) * 0.25;
    
    // Periodic pneumatic piston slam
    float slam = pow(sin(TIME * uSpeed * 3.14159265), 8.0) * 0.08 - kick;
    
    // Normal estimation via finite differences
    vec2 e = vec2(0.005, 0.0);
    float h = mapSlab(uv, slam);
    float hx = mapSlab(uv + e.xy, slam) - mapSlab(uv - e.xy, slam);
    float hy = mapSlab(uv + e.yx, slam) - mapSlab(uv - e.yx, slam);
    vec3 n = normalize(vec3(-hx, -hy, 0.08));
    
    vec3 col = vec3(0.0);
    
    if (h > 0.001) {
        // Sweeping orbit work-light
        vec3 lightPos = vec3(cos(TIME * uSpeed * 2.0) * 0.8, sin(TIME * uSpeed * 1.5) * 0.6, 0.7);
        vec3 p3 = vec3(uv, h * 0.2);
        vec3 lDir = normalize(lightPos - p3);
        vec3 vDir = vec3(0.0, 0.0, 1.0);
        vec3 hDir = normalize(lDir + vDir);
        
        float diff = max(dot(n, lDir), 0.0);
        float spec = pow(max(dot(n, hDir), 0.0), uSpecularCut);
        
        // Brushed gunmetal base
        vec3 gunmetal = vec3(0.2, 0.22, 0.26) * (diff * 0.8 + 0.15);
        vec3 specular = vec3(0.9, 0.95, 1.0) * spec * 1.4;
        
        // Recessed warning slits
        float slit = smoothstep(0.06, 0.01, abs(abs(uv.x) - (uAperture + slam + 0.08)));
        vec3 neonSlit = vec3(1.0, 0.08, 0.02) * slit * 2.5;
        
        col = gunmetal + specular + neonSlit;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
