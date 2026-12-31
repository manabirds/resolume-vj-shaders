/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking dual-arc circuit tracks weave along the outer frame edges while emitting synchronized traveling light bursts around a pitch-black center safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash12(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * .1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float n = hash12(id);
    if (n > 0.5) gv.x *= -1.0;
    
    vec2 d1 = gv - 0.5;
    vec2 d2 = gv + 0.5;
    float dist1 = abs(length(d1) - 0.5);
    float dist2 = abs(length(d2) - 0.5);
    float arcDist = min(dist1, dist2);
    
    float line = smoothstep(uLineWidth, uLineWidth * 0.2, arcDist);
    float pulse = sin(length(uv) * 12.0 - t * 4.0 + audio * 3.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.05, 0.7, 1.0) * line * (pulse + 0.5);
    col += vec3(0.8, 0.2, 1.0) * smoothstep(0.12, 0.0, arcDist) * audio;
    
    float centerMask = smoothstep(0.2, 0.45, length(uv));
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
