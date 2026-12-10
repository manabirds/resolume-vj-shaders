/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gateSpacing", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beatCycle = 0.5 + 0.5 * cos(phase * 6.2831853);

    // Keep center strictly clear for layering
    float centerDist = length(uv);
    if (centerDist < 0.25 + 0.1 * audioBass) {
        gl_FragColor = vec4(0.0);
        return;
    }

    // 2.5D SDF architectural framing
    vec3 col = vec3(0.0);
    vec2 p = uv * 3.0;
    float d = 1e5;
    
    // Interlocking brutalist monolith frames
    p.x += sin(t + p.y * 0.5) * 0.1;
    vec2 ip = abs(p) - vec2(1.2, 0.8);
    float box = max(ip.x, ip.y);
    
    // Repeating industrial circuit gates
    float gateZ = mod(p.y + t, gateSpacing) - gateSpacing * 0.5;
    float gate = abs(gateZ) - 0.08;
    
    // Lighting & Metallic Specular
    vec3 lightPos = vec3(cos(t) * 2.0, sin(t) * 2.0, 1.5);
    vec2 st = fract(p * 2.0) - 0.5;
    float normalDist = length(st);
    float spec = pow(max(0.0, 1.0 - normalDist), specularPower);
    
    float structure = min(box, gate);
    if (structure < 0.05) {
        vec3 metalBase = vec3(0.15, 0.18, 0.22);
        vec3 highlight = accentColor.rgb * (spec * laserGlow + audioMed * 0.5);
        col = metalBase + highlight;
        col += vec3(0.02 * sin(p.x * 10.0));
    }

    // Sharp neon rim edges
    float rim = smoothstep(0.02, 0.0, abs(structure));
    col += accentColor.rgb * rim * (1.2 + audioHigh * 1.5);

    // Strict black background
    col *= smoothstep(0.24, 0.4, centerDist);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
