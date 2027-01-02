/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Floating optical ribbons display shifting soap-bubble rainbow interference colors computed directly from physical path-difference formulas.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProg * 6.2831853;
    
    float wave = sin(uv.x * 4.0 + t) * 0.3;
    float dist = abs(uv.y - wave);
    float ribbon = smoothstep(0.15, 0.0, dist);
    
    float pathDiff = uFilmThickness * (dist + 0.5 * sin(t));
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (pathDiff + vec3(0.0, 0.33, 0.67)));
    
    vec3 col = iridescence * ribbon * uGlow;
    col = acesApprox(col);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
