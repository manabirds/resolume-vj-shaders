/*{ "ISFVSN": "2.0", "TYPE": "AUTO", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred geometry star polygon wireframe lattice framing a clean pitch-black center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
    
    float seg = 6.2831853 / uVertices;
    float a = mod(theta + t, seg) - seg * 0.5;
    float d = abs(a) * r * uScale;
    
    float lattice = smoothstep(0.02, 0.0, abs(fract(d * uChordStep) - 0.5) - 0.1);
    lattice *= smoothstep(uCenterGap, uCenterGap + 0.1, r);
    
    vec3 col = vec3(0.0);
    vec3 colCyan = vec3(0.0, 0.9, 1.0);
    vec3 colWhite = vec3(0.9, 0.95, 1.0);
    vec3 colViolet = vec3(0.7, 0.3, 1.0);
    
    col += colCyan * lattice * uGlow;
    col += colWhite * smoothstep(0.7, 0.72, r) * (0.5 + audioP);
    col += colViolet * (1.0 - smoothstep(uCenterGap, uCenterGap + 0.05, r)) * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
