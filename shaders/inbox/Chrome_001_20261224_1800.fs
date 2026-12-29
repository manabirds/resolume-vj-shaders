/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Futuristic Y2K Liquid Chrome and Mercury Slime background", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uShininess", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

float fbm(vec2 st) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(st);
        st = st * 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = shapeAudio(uAudioLow);
    
    vec2 q = uv;
    q.x += fbm(uv + vec2(t * 0.2, 0.0));
    q.y += fbm(uv - vec2(0.0, t * 0.2));
    
    float h = fbm(q * 1.5 + vec2(audioKick * 0.5));
    
    vec2 eps = vec2(0.01, 0.0);
    float hx = fbm((q + eps) * 1.5) - fbm((q - eps) * 1.5);
    float hy = fbm((q + eps.yx) * 1.5) - fbm((q - eps.yx) * 1.5);
    vec3 normal = normalize(vec3(-hx, -hy, 0.2));
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32.0) * uShininess;
    
    vec3 iridColor = 0.5 + 0.5 * cos(h * 6.28318 + vec3(0.0, 2.0, 4.0) + t);
    vec3 col = mix(vec3(0.1, 0.12, 0.15), iridColor, uIridescence * h) * diff + vec3(spec);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
