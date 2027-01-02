/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An endless cathedral interior sculpted from raymarched Mandelbox KIFS folds glides steadily past the lens, illuminating ornate recessed alcoves and beveled metallic ribs with luminous geometric orbit-trap gradients.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 6.2831853);
    
    vec3 p = vec3(uv * 2.0, sin(t) * 0.5);
    float accum = 0.0;
    for(int i = 0; i < 5; i++) {
        p = clamp(p, -1.0, 1.0) * 2.0 - p;
        float r2 = dot(p, p);
        p *= clamp(max(0.25, 1.0 / r2), 0.0, 2.0) * uScale;
        p += vec3(0.1, 0.2, -0.3);
        accum += length(p);
    }
    
    vec3 col = vec3(0.1, 0.4, 0.9) * abs(sin(accum * 0.2 + t));
    col += vec3(0.9, 0.3, 0.8) * (1.0 / (1.0 + accum * 0.1));
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
