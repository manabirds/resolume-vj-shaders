/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glossy liquid-chrome metaballs merge and separate organically, reflecting animated environmental lights with razor-sharp specular highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSh = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    for(int i = 0; i < 10; i++) {
        if(float(i) >= float(count)) break;
        float fi = float(i) * 1.57;
        vec2 center = vec2(sin(t * 0.7 + fi) * 0.3, cos(t * 0.9 + fi * 1.3) * 0.3);
        vec2 d = uv - center;
        float distSq = dot(d, d) + 0.02;
        float contrib = (0.05 + audioSh * 0.02) / distSq;
        phi += contrib;
        grad += -2.0 * d * contrib / distSq;
    }
    float surface = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 normal = normalize(vec3(grad, 0.5));
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0,0,1)), 0.0), 24.0);
    vec3 col = mix(vec3(0.02, 0.04, 0.08), vec3(0.7, 0.85, 1.0), surface * uChromeContrast);
    col += vec3(1.0, 0.9, 0.8) * spec * surface;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
