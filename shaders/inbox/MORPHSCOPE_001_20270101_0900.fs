/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An envelope-triggered CRT electron beam smoothly morphs between a taut circular ring and an inward-curved N-point star, igniting transient cusp spikes around a spotless pitch-black interior." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float modVal = uMorph + 0.2 * sin(t);
    float targetR = uCenterGap + 0.15 * (1.0 - modVal * 0.5 + 0.3 * modVal * cos(uPoints * th));
    
    float d = abs(r - targetR);
    float trace = smoothstep(0.012, 0.001, d);
    
    vec3 phosphor = mix(vec3(1.0, 0.7, 0.27), vec3(0.13, 0.83, 0.93), 0.5 + 0.5 * sin(th * 2.0 + t));
    col += trace * phosphor * uGlow * (1.0 + uAudioGain * 0.5);
    
    // Enforce dark center safe zone
    if (r < uCenterGap - 0.02) col = vec3(0.0);
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
