/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float cT = cos(t);
    float sT = sin(t);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    a += sin(r * complexity - t * 2.0) * twist + cT * 0.5;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float f = sin(p.x * 5.0 + sT) + cos(p.y * 5.0 + cT);
    f += sin(r * 4.0 - t * 3.0);
    
    vec3 col = hsv2rgb(vec3(fract(hueShift + f * 0.2 + r * 0.3), 0.9, 0.9));
    col *= smoothstep(2.0, 0.1, r) * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
