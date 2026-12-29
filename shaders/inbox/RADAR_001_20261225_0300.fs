/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings and target blips.", "CATEGORIES": [ "RADAR", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float aHigh = shapeAudio(uAudioHigh);
    
    // Range rings
    float rings = smoothstep(0.015, 0.0, abs(fract(r * uRings) - 0.5) - 0.45);
    col += vec3(0.0, 0.5, 0.8) * rings * 0.6;
    
    // Sweep beam
    float sweepAngle = mod(-t * 2.0, 6.2831853);
    float angleDiff = mod(theta - sweepAngle, 6.2831853);
    float sweep = exp(-uSweepFade * angleDiff) * step(r, 0.5);
    col += vec3(0.2, 1.0, 0.6) * sweep * (1.0 + aHigh);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
