/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.1, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * 2.0;
    float r = length(p);
    
    float audioKick = 1.0 + audioBass * 1.2;
    
    vec3 col = vec3(0.0);
    
    // Industrial framing pillars
    float gridX = abs(fract(p.x * 2.0 + t * 0.2) - 0.5);
    float gridY = abs(fract(p.y * 2.0) - 0.5);
    float pillar = smoothstep(0.45, 0.48, max(abs(p.x), abs(p.y)));
    
    vec3 metalBase = vec3(0.15, 0.18, 0.22) * (1.0 - pillar * 0.5);
    
    // Rotating heavy mechanical aperture
    float a = atan(p.y, p.x) + t;
    float blades = sin(a * 4.0) * 0.5 + 0.5;
    float aperture = smoothstep(0.5, 0.52, r * (0.8 + 0.2 * blades));
    
    // Laser core elements
    float laserBeam = smoothstep(0.08, 0.0, abs(p.y + sin(p.x * 3.0 + t * 4.0) * 0.3));
    laserBeam *= smoothstep(1.5, 0.2, r);
    
    vec3 laserColMix = mix(laserColor.rgb, hsv2rgb(vec3(hueShift, 0.9, 1.0)), 0.3);
    
    col += metalBase * (0.5 + metalRoughness * 0.5);
    col += laserColMix * laserBeam * audioKick * glowIntensity * 2.0;
    
    // Center accent glow
    float coreGlow = smoothstep(0.3, 0.0, r);
    col += laserColMix * coreGlow * audioKick * 1.5;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
