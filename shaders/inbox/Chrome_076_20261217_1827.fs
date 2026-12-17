/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K liquid mercury chrome surface",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heightField(vec2 p, vec2 tCirc) {
    float h = 0.0;
    vec2 q = p;
    for (int i = 1; i <= 3; i++) {
        float fi = float(i);
        q += vec2(sin(q.y * 1.5 + tCirc.x * fi), cos(q.x * 1.5 + tCirc.y * fi));
        h += sin(dot(q, vec2(1.2, 0.8))) / fi;
        q *= 1.4;
    }
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    vec2 eps = vec2(0.008, 0.0);
    float h0 = heightField(p, tCirc);
    float hx = heightField(p + eps.xy, tCirc);
    float hy = heightField(p + eps.yx, tCirc);
    
    vec3 normal = normalize(vec3((h0 - hx) / eps.x, (h0 - hy) / eps.x, 1.2));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 ref = reflect(-viewDir, normal);
    float spec = pow(max(dot(ref, lightDir), 0.0), 32.0) * specularIntensity;
    float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
    
    vec3 iri = 0.5 + 0.5 * cos(ref.y * 5.0 + vec3(0.0, 2.0, 4.0) + hueShift * 6.28318);
    vec3 chrome = vec3(0.1, 0.12, 0.15) + diff * vec3(0.4) + spec * vec3(1.2) + fresnel * iri * iridescence;
    chrome += audioBass * 0.3 * vec3(0.2, 0.5, 0.8);
    
    chrome = chrome / (chrome + vec3(0.7));
    gl_FragColor = vec4(chrome, 1.0);
}
