/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserThickness", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.008, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.5, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec3 col = vec3(0.0);
    float zProgress = mod(TIME * speed * 2.0, 1.0);
    
    // 16 Instanced 3D Neon Gates rushing toward viewer
    for (int i = 0; i < 16; i++) {
        float fi = float(i);
        float z = fi - zProgress;
        if (z < 0.2) continue;
        
        float pScale = tunnelFov / z;
        vec2 p = uv * pScale;
        
        // Rotate alternating gates
        float rotAngle = sin(fi * 0.4 + loopT) * 0.3;
        mat2 m = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
        p = m * p;
        
        float dHex = abs(sdHexagon(p, 1.0 + 0.1 * sin(fi * 1.5 + loopT))) - laserThickness;
        float beam = smoothstep(0.03 * pScale, 0.0, abs(dHex));
        float thickGlow = 0.015 / (abs(dHex) + 0.02) * glowIntensity;
        
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, mod(fi, 2.0));
        float fade = smoothstep(16.0, 2.0, z) * smoothstep(0.1, 0.8, z);
        
        col += gateCol * (beam * 2.0 + thickGlow) * fade * (1.0 + beat * 0.6);
    }
    
    // Center laser vanishing crosshair
    float crossHair = smoothstep(0.003, 0.0, min(abs(uv.x), abs(uv.y))) * smoothstep(0.3, 0.0, length(uv));
    col += primaryColor.rgb * crossHair * 2.0;
    
    // Hue rotation
    if (hueShift > 0.001) {
        float a = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(a) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(a);
        col = clamp(rot * col, 0.0, 3.0);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
