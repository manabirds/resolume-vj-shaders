/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glossy liquid-chrome metaballs merge and separate with sharp analytical surface normals reflecting stark neon rim highlights across the entire display frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    
    for(int i = 0; i < 10; i++) {
        if(float(i) >= float(count)) continue;
        float fi = float(i);
        float angle = t + fi * 1.2566;
        vec2 center = vec2(sin(angle * 0.7), cos(angle * 1.3)) * (0.3 + 0.1 * sin(fi));
        vec2 d = uv - center;
        float r2 = dot(d, d) + 0.01;
        float invR2 = 1.0 / r2;
        phi += invR2;
        grad += -2.0 * d * (invR2 * invR2);
    }
    
    float threshold = 25.0 - audio * 5.0;
    float surface = smoothstep(threshold - uSmoothness, threshold + uSmoothness, phi);
    
    vec3 n = normalize(vec3(grad, 0.5));
    vec3 ref = reflect(vec3(0.0, 0.0, -1.0), n);
    vec3 col = 0.5 + 0.5 * cos(ref.x * uChromeContrast + vec3(0.0, 1.0, 2.0));
    
    col *= surface;
    col += vec3(0.0, 0.8, 1.0) * pow(clamp(1.0 - abs(n.z), 0.0, 1.0), 3.0) * surface;
    
    gl_FragColor = vec4(col, 1.0);
}
