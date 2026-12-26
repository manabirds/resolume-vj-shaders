/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe compass featuring tilted elliptical orbital rings rotates smoothly against deep negative space with precise degree tick marks.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopP = mod(TIME * uSpeed * 0.2, 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    // Outer ticks
    float tickAngle = mod(theta * uTicks / 6.2831853, 1.0);
    float tickMask = smoothstep(0.8, 0.9, abs(tickAngle - 0.5) * 2.0);
    float ringMask = abs(r - 0.42);
    float outerRing = (1.0 - smoothstep(0.0, 0.01, ringMask)) * tickMask;
    col += vec3(0.9, 0.7, 0.2) * outerRing * 1.5;
    
    // 4-Layer Elliptical Orbits (constant-bound loop)
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float angleOffset = t * (fi * 0.5 + 1.0) * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0);
        
        // Tilted projection matrix simulation
        float cA = cos(angleOffset);
        float sA = sin(angleOffset);
        vec2 pRot = vec2(uv.x * cA - uv.y * sA, uv.x * sA + uv.y * cA);
        pRot.y /= (0.3 + uTilt * 0.5);
        
        float distEllipse = abs(length(pRot) - (0.2 + fi * 0.06));
        float orbitGlow = 0.005 / max(distEllipse, 0.001);
        
        vec3 orbitColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.9, 0.8), fi / 3.0);
        col += orbitColor * orbitGlow * (0.5 + 0.5 * pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
    }
    
    // Star pointer center
    float star4 = abs(sin(theta * 4.0 + t)) * smoothstep(0.3, 0.0, r);
    col += vec3(1.0) * star4 * 2.0;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
