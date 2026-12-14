/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.7, 0.8, 0.9, 1.0] } ] }*/
float noise(vec2 p) {
    return sin(p.x) * sin(p.y);
}

float fbm(vec2 p, float t) {
    float f = 0.0;
    float w = 0.5;
    for(int i = 0; i < 3; i++) {
        p += vec2(sin(t * 0.5), cos(t * 0.5));
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    
    vec2 p = uv * complexity;
    float n1 = fbm(p + vec2(sin(t), cos(t)), t);
    float n2 = fbm(p - vec2(cos(t), sin(t)), t * 0.8);
    
    vec2 normalCoord = uv + vec2(n1, n2) * 0.3;
    
    float eps = 0.01;
    float nx = fbm(p + vec2(eps, 0.0), t) - fbm(p - vec2(eps, 0.0), t);
    float ny = fbm(p + vec2(0.0, eps), t) - fbm(p - vec2(0.0, eps), t);
    vec3 normal = normalize(vec3(-nx * 5.0, -ny * 5.0, 1.0));
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 16.0);
    
    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
    
    vec3 iridColor = 0.5 + 0.5 * cos(fresnel * 6.2831853 + vec3(0.0, 2.0, 4.0) + t);
    
    vec3 col = vec3(0.0);
    vec3 baseMetal = primaryColor.rgb;
    
    col += baseMetal * (diff * 0.5 + 0.2);
    col += vec3(1.0) * spec * glowIntensity;
    col += iridColor * fresnel * iridescence;
    
    col += vec3(0.01);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
