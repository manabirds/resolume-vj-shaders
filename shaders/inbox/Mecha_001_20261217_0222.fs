/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGear(vec2 p, float r, float teeth) {
    float d = length(p) - r;
    float a = atan(p.y, p.x);
    float tooth = sin(a * teeth) * 0.04;
    return d + tooth;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0 + phase) * 6.2831853;
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 p = uv * gearScale;
    float r = length(p);
    
    // Rotate inner and outer gear parts
    float a1 = atan(p.y, p.x) + t * 0.5;
    float a2 = atan(p.y, p.x) - t * 0.3;
    vec2 p1 = vec2(cos(a1), sin(a1)) * r;
    vec2 p2 = vec2(cos(a2), sin(a2)) * r;
    
    float g1 = abs(sdGear(p1, 0.65, 12.0)) - 0.02;
    float g2 = abs(sdGear(p2, 0.45, 8.0)) - 0.015;
    float core = length(p) - (0.2 + 0.05 * sin(t * 2.0) + audioBass * corePulse * 0.1);
    
    // 2.5D Lighting & Metallic reflections
    vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 1.0));
    vec3 normal = normalize(vec3(p.x, p.y, 0.3));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0,0,1)), 0.0), 16.0) * metallic;
    
    vec3 metalCol = vec3(0.4, 0.45, 0.5) * diff + vec3(spec);
    vec3 neonColor = hsv2rgb(vec3(hueShift, 0.8, 1.0));
    
    vec3 color = vec3(0.0);
    color += metalCol * smoothstep(0.01, 0.0, g1);
    color += metalCol * 1.2 * smoothstep(0.01, 0.0, g2);
    
    // Plasma Core Glow
    float coreGlow = smoothstep(0.25, 0.0, abs(core)) * glowIntensity;
    color += neonColor * coreGlow * (1.5 + audioMed * 0.8);
    color += neonColor * (0.01 / (abs(g1) + 0.01)) * 0.3;
    
    float alpha = clamp(max(color.r, max(color.g, color.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(color, alpha);
}
