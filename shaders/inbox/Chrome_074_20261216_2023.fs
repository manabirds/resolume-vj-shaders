/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid chrome & mercury fluid rainbow sheen loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.9, 0.95, 1.0, 1.0] }
  ]
}*/
float fluidHeight(vec2 p, float t) {
    float h = sin(p.x * 2.1 + t) * cos(p.y * 1.9 + t * 0.8);
    vec2 q = p + vec2(sin(p.y * 2.5 + t), cos(p.x * 2.5 - t));
    h += sin(q.x * 3.2 - t * 1.2) * cos(q.y * 3.0 + t * 1.5) * 0.5;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    vec2 p = uv * fluidScale;
    float h = fluidHeight(p, t);
    
    vec2 eps = vec2(0.01, 0.0);
    float hx = fluidHeight(p + eps.xy, t) - fluidHeight(p - eps.xy, t);
    float hy = fluidHeight(p + eps.yx, t) - fluidHeight(p - eps.yx, t);
    vec3 normal = normalize(vec3(-hx, -hy, eps.x * 4.0));
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-viewDir, normal);
    
    // Studio reflection mapping
    float env = pow(abs(ref.y), 4.0) * 1.8 + pow(abs(ref.x), 8.0) * 1.2;
    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
    
    // Thin-film iridescent rainbow sheen
    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (normal.z * 2.0 + ref.x * 1.5 + hueShift + vec3(0.0, 0.33, 0.67)));
    
    vec3 chrome = vec3(env) * tintColor.rgb + fresnel * vec3(1.2);
    chrome = mix(chrome, chrome * rainbow * 2.2, iridescence);
    chrome *= glowIntensity * (1.0 + audioMed * 0.4);
    
    gl_FragColor = vec4(chrome, 1.0);
}
