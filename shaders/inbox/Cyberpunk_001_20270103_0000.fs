/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A massive open-air festival stage features towering orthogonal neon pylons emitting thick volumetric laser sheets across a pitch-black background.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    vec3 col = vec3(0.0);
    
    float gateBox = max(abs(uv.x) - 0.4, abs(uv.y) - 0.6);
    float gateEdge = smoothstep(0.02, 0.0, abs(gateBox));
    col += vec3(0.0, 0.9, 1.0) * gateEdge * uGlow;
    
    float lasers = sin(uv.x * 20.0 + t * 6.0) * cos(uv.y * 15.0 - t * 4.0);
    col += vec3(1.0, 0.0, 0.5) * max(lasers, 0.0) * 0.4 * (1.0 + 0.5 * sin(t * 3.14));
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
