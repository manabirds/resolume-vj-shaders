/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "Max": 12.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segCount = segments;
    float an = 6.2831853 / segCount;
    a = mod(a, an) - an * 0.5;
    
    vec2 uv2 = vec2(cos(a), sin(a)) * r;
    
    float depth = 1.0 / (r + 0.1) + t * 0.5;
    float angleMorph = a * segCount + depth * twist;
    
    float pattern = sin(angleMorph) * cos(depth * 3.0);
    pattern = abs(pattern);
    pattern = pow(0.05 / pattern, 1.2);
    
    float ring = sin(depth * 6.0 - t * 2.0);
    ring = smoothstep(0.9, 1.0, abs(ring));
    
    vec3 col = vec3(0.0);
    vec3 baseCol = primaryColor.rgb;
    vec3 accentCol = vec3(0.1, 0.9, 1.0);
    
    col += baseCol * pattern * 0.8;
    col += accentCol * ring * (1.0 - r * 0.5);
    
    float centerGlow = smoothstep(0.8, 0.0, r);
    col += accentCol * centerGlow * 0.3;
    
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
