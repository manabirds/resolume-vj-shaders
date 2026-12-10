/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Hex Gate Tunnel",
  "CREDIT": "Resolume VJ Master",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.55, 1.0] }
  ]
}*/

vec2 rot(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Beat & audio reactive pulse
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioKick = max(audioBass * 1.5, beat * 0.4);
    
    float forward = (TIME * 4.0 * speed) + (phase * 1.5);
    
    vec3 finalColor = vec3(0.0);
    
    // 3D Perspective Ray accumulation for neon gates
    const int GATES = 22;
    float zStep = 1.0 / float(GATES);
    
    for (int i = 1; i <= GATES; i++) {
        float fi = float(i);
        // Depth offset moving towards camera
        float z = fract(fi * zStep - forward * 0.15 * gateDensity);
        if (z < 0.03) continue; // Clip near camera plane to prevent blowout
        
        float dist = z * 14.0;
        vec2 p = uv * dist;
        
        // Dynamic twist and pulse along depth
        float angle = z * twist * 3.14159 + (TIME * 0.4);
        p = rot(p, angle);
        
        // Gate structure: Hexagon contour
        float radius = 1.6 + sin(fi * 0.7 + TIME * 2.0) * 0.15 + audioKick * 0.25;
        float d = abs(sdHexagon(p, radius)) - 0.03;
        
        // Volumetric line glow
        float lineGlow = 0.045 / (max(d, 0.0) + 0.015);
        
        // Add 6 radial laser corner braces on gates
        float aCorner = atan(p.y, p.x);
        float spoke = abs(sin(aCorner * 3.0));
        float laserGlow = (0.015 / (spoke + 0.08)) * smoothstep(radius * 0.6, radius * 1.4, length(p)) * laserBeams;
        
        // Color interpolation (Alternating Electric Cyan & Hot Magenta + HueShift)
        float mixVal = 0.5 + 0.5 * sin(fi * 0.6 + TIME);
        vec3 gateCol = mix(accentColor.rgb, secondaryColor.rgb, mixVal);
        
        // Apply global HueShift
        if (hueShift > 0.001) {
            gateCol = hsv2rgb(vec3(fract(mixVal * 0.4 + hueShift + TIME * 0.05), 0.9, 1.0));
        }
        
        // Depth attenuation and volumetric fog falloff
        float fog = smoothstep(14.0, 1.5, dist) * smoothstep(0.02, 0.25, z);
        
        finalColor += (gateCol * lineGlow + vec3(1.0, 0.8, 0.9) * laserGlow) * fog * glowPower;
    }
    
    // High-impact center cross laser spotlight
    vec2 uvRot = rot(uv, TIME * 0.2);
    float crossLasers = 0.004 / (abs(uvRot.x * uvRot.y) + 0.008);
    crossLasers *= smoothstep(0.8, 0.0, length(uv));
    finalColor += accentColor.rgb * crossLasers * (0.6 + audioKick * 0.8) * laserBeams;
    
    // Tone mapping to keep contrast crisp and avoid white wash
    finalColor = finalColor / (1.0 + finalColor * 0.45);
    finalColor = pow(finalColor, vec3(1.15));
    
    // Resolume Layer 3 Add/Screen Alpha Rule
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}