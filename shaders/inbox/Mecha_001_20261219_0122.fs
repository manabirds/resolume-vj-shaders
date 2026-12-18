/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Sci-Fi Mecha & Reactor Core",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "metallicColor", "TYPE": "color", "DEFAULT": [0.2, 0.4, 0.6, 1.0] },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.0, 1.0] }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float speedSign, float t) {
    float a = atan(p.y, p.x) + t * speedSign;
    float d = length(p) - r;
    float tooth = sin(a * teeth) * 0.02;
    return abs(d + tooth) - 0.01;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + audioBass * 0.5);
    
    // Light Orbit
    vec3 lightPos = vec3(cos(t) * 0.6, sin(t) * 0.6, 0.5);
    
    // Layered mechanical components
    float teeth = floor(gearComplexity);
    float gear1 = sdGear(uv, 0.35, teeth, 1.0, t);
    float gear2 = sdGear(uv, 0.25, teeth * 0.75, -1.5, t);
    
    float dist = min(gear1, gear2);
    
    // Normal creation for 2.5D metallic shading
    vec2 eps = vec2(0.002, 0.0);
    float nx = sdGear(uv + eps.xy, 0.35, teeth, 1.0, t) - sdGear(uv - eps.xy, 0.35, teeth, 1.0, t);
    float ny = sdGear(uv + eps.yx, 0.35, teeth, 1.0, t) - sdGear(uv - eps.yx, 0.35, teeth, 1.0, t);
    vec3 norm = normalize(vec3(-nx, -ny, 0.05));
    
    vec3 surfacePos = vec3(uv, 0.0);
    vec3 lightDir = normalize(lightPos - surfacePos);
    float diff = max(dot(norm, lightDir), 0.1);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0,0,1)), 0.0), 16.0);
    
    // Base Metallic Geometry
    vec3 metal = metallicColor.rgb * diff + vec3(spec);
    vec3 finalCol = mix(vec3(0.02), metal, smoothstep(0.005, 0.0, dist));
    
    // Energy Core Plasma Ring
    float r = length(uv);
    float core = smoothstep(0.12 + bPulse * 0.03, 0.0, r);
    float ring = smoothstep(0.02, 0.0, abs(r - 0.18 - sin(t * 2.0) * 0.01));
    
    vec3 energy = neonColor.rgb * (core * 2.0 + ring * 1.5) * coreGlow;
    finalCol += energy;
    
    // Reticle sweep
    float sweep = smoothstep(0.02, 0.0, abs(atan(uv.y, uv.x) - mod(t * 2.0, 6.2831853) + 3.14159));
    finalCol += neonColor.rgb * sweep * 0.5 * smoothstep(0.45, 0.1, r);
    
    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
