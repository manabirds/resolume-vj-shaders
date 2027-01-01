/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked great circles of a 4D Hopf fibration rotate smoothly to form a luminous floating halo.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float ring = sin(r * 15.0 - t * 3.0 + theta * 4.0);
    ring = pow(clamp(ring, 0.0, 1.0), 16.0);
    
    float mask = smoothstep(uCenterGap, uCenterGap + 0.1, r);
    float outerFade = 1.0 - smoothstep(1.2, 1.5, r);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * ring * mask * outerFade * uGlow;
    col += vec3(0.6, 0.0, 1.0) * ring * mask * 0.5;
    
    col = acesApprox(col);
    float luma = dot(col, vec2(0.299, 0.587));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
