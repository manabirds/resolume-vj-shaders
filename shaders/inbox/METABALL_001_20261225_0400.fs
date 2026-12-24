/*{ "ISFVSN": "2.0", "CATEGORIES": [ "METABALL" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uBlobCount) break;
        float fi = float(i);
        vec2 pos = vec2(sin(t + fi * 1.5), cos(t * 0.8 + fi * 2.1)) * 0.3;
        vec2 d = uv - pos;
        float distSq = dot(d, d);
        float p = 0.02 / (distSq + 0.001);
        phi += p;
        grad += -2.0 * d * p / (distSq + 0.001);
    }
    
    float mask = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 normal = normalize(vec3(grad, 0.5));
    vec3 col = mix(vec3(0.0), vec3(0.1, 0.7, 1.0) * uChromeContrast + normal.z * 0.5, mask);
    col += vec3(0.8, 0.2, 1.0) * pow(mask, 4.0) * (1.0 + audio);
    gl_FragColor = vec4(col, 1.0);
}
