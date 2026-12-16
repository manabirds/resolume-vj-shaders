/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mecha reactor core and interlocked toothed gears overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularHardness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.05, 1.0] }
  ]
}*/
float gearSDF(vec2 p, float r, float teeth, float rot) {
    float a = atan(p.y, p.x) + rot;
    float d = length(p);
    float tooth = sin(a * teeth) * 0.04;
    return d - (r + tooth);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    float g1 = gearSDF(uv, 0.38, gearTeeth, t);
    float g2 = gearSDF(uv, 0.26, gearTeeth * 0.75, -t * 1.5);
    float ring = abs(length(uv) - 0.46) - 0.015;
    float centerCore = length(uv) - 0.12;
    
    // Combine SDF for normal lighting
    float d = min(min(abs(g1) - 0.02, abs(g2) - 0.02), min(ring, centerCore));
    
    // 2.5D normal approximation
    vec2 eps = vec2(0.003, 0.0);
    float nx = (min(abs(gearSDF(uv + eps.xy, 0.38, gearTeeth, t)) - 0.02, length(uv + eps.xy) - 0.12) - 
                min(abs(gearSDF(uv - eps.xy, 0.38, gearTeeth, t)) - 0.02, length(uv - eps.xy) - 0.12)) / (2.0 * eps.x);
    float ny = (min(abs(gearSDF(uv + eps.yx, 0.38, gearTeeth, t)) - 0.02, length(uv + eps.yx) - 0.12) - 
                min(abs(gearSDF(uv - eps.yx, 0.38, gearTeeth, t)) - 0.02, length(uv - eps.yx) - 0.12)) / (2.0 * eps.x);
    vec3 normal = normalize(vec3(-nx, -ny, 0.3));
    
    vec3 lightPos = vec3(cos(t * 2.0) * 0.6, sin(t * 2.0) * 0.6, 0.8);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), specularHardness);
    
    float mask = smoothstep(0.015, 0.0, d);
    float corePulse = (0.5 + 0.5 * sin(t * 4.0)) * (1.0 + audioBass * 0.8);
    float coreGlow = 0.04 / (length(uv) * 1.5 + 0.02) * corePulse;
    
    vec3 col = vec3(0.0);
    vec3 matCol = mix(vec3(0.4, 0.45, 0.5), accentColor.rgb, step(0.32, length(uv)));
    col += (diff * matCol + spec * vec3(1.0)) * mask;
    col += coreGlow * coreColor.rgb * glowIntensity;
    col += smoothstep(0.02, 0.0, abs(d)) * coreColor.rgb * 1.5;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
