/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical sacred-geometry star polygon wireframe lattice framing a center safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.05 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * 0.2;
    
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float segment = 6.2831853 / uVertices;
    float ia = mod(a, segment) - segment * 0.5;
    vec2 p = vec2(sin(ia), cos(ia)) * r;
    
    float d = abs(p.x) - (0.3 + audioLow * 0.05);
    float safeMask = step(uCenterGap, r);
    float lattice = smoothstep(0.008, 0.0, abs(d)) * safeMask;
    
    float outerRing = smoothstep(0.006, 0.0, abs(r - (0.5 + audioHigh * 0.05)));
    
    float intensity = (lattice + outerRing) * (uGlow * 30.0);
    vec3 col = vec3(0.8, 0.95, 1.0) * intensity + vec3(0.0, 0.8, 1.0) * lattice * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
