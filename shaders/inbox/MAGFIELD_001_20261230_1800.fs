/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines radiate gracefully between twin poles separated across a deep pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    
    vec2 d1 = uv - p1;
    vec2 d2 = uv - p2;
    float r1 = max(dot(d1, d1), 1e-4);
    float r2 = max(dot(d2, d2), 1e-4);
    
    float streamVal = (d1.y / r1) - (d2.y / r2);
    float grid = abs(sin(streamVal * uFieldDensity + t * uPulseRate));
    grid = pow(1.0 - smoothstep(0.0, 0.15, grid), 3.0);
    
    vec3 col = vec3(0.0, 0.7, 1.0) * grid * uGlow * (1.0 + audio * 1.5);
    col += vec3(0.4, 0.1, 0.9) * (1.0 / (length(d1) * 10.0 + 1.0)) * 0.5;
    col += vec3(0.4, 0.1, 0.9) * (1.0 / (length(d2) * 10.0 + 1.0)) * 0.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
