/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A golden-ratio Fibonacci phyllotaxis lattice of glowing diamond nodes expands outward from a dense central seed point.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.05, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioVal = 0.22 + 0.14 * sin(t * 2.0);
    float beat = pow(clamp(max(uAudioLow, audioVal), 0.0, 1.0), 2.5);
    
    float spiral = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
    float grid = abs(spiral);
    float fw = max(fwidth(grid), 1e-4);
    float nodes = smoothstep(uNodeSize, 0.0, grid) * smoothstep(uCenterGap, uCenterGap + 0.1, r);
    
    vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(0.5, 0.1, 0.9), clamp(r * uScale * 0.3, 0.0, 1.0));
    col += vec3(1.0, 1.0, 1.0) * nodes * (1.0 + beat * 2.0) * uGlow;
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.05, r);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
