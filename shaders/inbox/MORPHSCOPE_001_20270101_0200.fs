/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A CRT vector ring morphs smoothly between a circle and a curved star.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioEnv = clamp(audioBass * uAudioGain, 0.0, 1.0);
    
    float morphVal = uMorph + 0.2 * sin(t) + audioEnv;
    float targetRadius = 0.4 + 0.15 * (1.0 - morphVal) + 0.15 * morphVal * abs(cos(uPoints * theta + t));
    
    float dist = abs(r - targetRadius);
    float trace = 0.008 / (dist + 0.002);
    
    vec3 col = vec3(0.0);
    vec3 cAmber = vec3(1.0, 0.7, 0.28);
    vec3 cCyan = vec3(0.13, 0.82, 0.93);
    
    col += mix(cAmber, cCyan, sin(t + theta) * 0.5 + 0.5) * trace;
    col *= smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * uGlow, alpha);
}
