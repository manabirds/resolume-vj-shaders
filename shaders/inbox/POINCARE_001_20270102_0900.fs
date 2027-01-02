/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Hyperbolic geodesic tiles shrink fractally toward the perimeter of a luminous Poincare disc encircled by a gleaming beveled golden rim.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    
    if (r > 0.98) {
        float rim = smoothstep(0.98, 1.0, r) * (1.0 - smoothstep(1.0, 1.02, r));
        gl_FragColor = vec4(vec3(1.0, 0.85, 0.4) * rim * 2.0, 1.0);
        return;
    }
    
    vec2 p = uv;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    int steps = 0;
    
    for (int i = 0; i < 8; i++) {
        float d = dot(p, p);
        if (d < 0.25 || d > 4.0) break;
        p = (p - vec2(sin(t * 0.2), cos(t * 0.2)) * 0.1) / d;
        steps++;
    }
    
    vec3 col = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + float(steps) * uHueStep + t);
    col *= uGlow * (1.0 - r);
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
