/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double-helix strand structure on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = shapeAudio(uAudioMid);
    
    vec2 p = vec2(uv.x + uv.y * 0.5, uv.y - uv.x * 0.5);
    float y1 = sin(p.x * uTwist + t);
    float y2 = -y1;
    float depth1 = cos(p.x * uTwist + t);
    float depth2 = -depth1;
    
    float d1 = abs(p.y - y1 * 0.3);
    float d2 = abs(p.y - y2 * 0.3);
    
    vec3 col = vec3(0.0);
    float thick1 = uGlow * (1.0 + depth1 * 0.5);
    float thick2 = uGlow * (1.0 + depth2 * 0.5);
    
    col += vec3(0.0, 0.8, 1.0) * (thick1 / (d1 + 0.002)) * (0.6 + depth1 * 0.4);
    col += vec3(0.0, 1.0, 0.6) * (thick2 / (d2 + 0.002)) * (0.6 + depth2 * 0.4);
    
    float rungStep = fract(p.x * uRungFreq * 0.2 + t * 0.5);
    if(rungStep < 0.15 && abs(p.y - (y1 * 0.3 + y2 * 0.3) * 0.5) < 0.15) {
        float rungDist = abs(p.y - mix(y1 * 0.3, y2 * 0.3, 0.5));
        col += vec3(1.0, 1.0, 1.0) * (uGlow * 2.0 / (rungDist + 0.005)) * (1.0 + audioPulse * 2.0);
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
