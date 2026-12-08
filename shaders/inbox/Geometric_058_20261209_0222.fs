/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.3 + phase * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float fold = density;
    a = mod(a, 6.2831853 / fold) - (3.14159265 / fold);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float d = 0.0;
    vec3 col = vec3(0.0);
    
    for (int i = 1; i < 5; i++) {
        float fi = float(i);
        p = abs(p) - (0.2 + 0.05 * audioBass);
        p *= mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
        d += length(sin(p * fi + t));
    }
    
    float intensity = smoothstep(0.0, 1.5, 1.0 / (d + 0.1));
    intensity *= (1.0 + audioVolume * 1.5);
    
    vec3 baseCol = primaryColor.rgb;
    vec3 shiftedCol = hsv2rgb(vec3(hueShift + t * 0.05 + r * 0.2, 0.8, 1.0));
    vec3 finalCol = mix(baseCol, shiftedCol, 0.5) * intensity * glow;
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}