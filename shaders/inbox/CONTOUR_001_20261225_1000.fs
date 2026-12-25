/*{ "ISFVSN": "2.0", "CATEGORIES": [ "CONTOUR" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float noise(vec2 p) {
    return sin(p.x * 3.0 + sin(p.y * 5.0)) * cos(p.y * 3.0 - cos(p.x * 3.0));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Perspective tilt
    uv.y += uTilt;
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    
    float h = 0.5 + 0.5 * noise(p);
    
    // Contour lines
    float f = h * uLevels;
    float contour = abs(fract(f) - 0.5) / fwidth(f);
    float line = smoothstep(0.15, 0.0, contour);
    
    vec3 col = vec3(0.0);
    vec3 topoColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), h);
    col += topoColor * line * (1.0 + audioPulse * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
