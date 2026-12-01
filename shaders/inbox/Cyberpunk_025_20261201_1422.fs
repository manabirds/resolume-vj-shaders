/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "SUMMARY": "High energy cyber highway and sweeping volumetric lasers.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "gridSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "perspective", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float drawLine(float p, float w) {
    return smoothstep(w, 0.0, abs(p));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    // Horizon 3D Perspective
    vec2 p = uv;
    p.y += 0.2;
    float z = perspective / (abs(p.y) + 0.001);
    vec2 gridUV = vec2(p.x * z, z + t * gridSpeed * 4.0);

    // Ground Neon Grid
    float gridLineX = abs(fract(gridUV.x) - 0.5);
    float gridLineY = abs(fract(gridUV.y) - 0.5);
    float grid = drawLine(gridLineX, 0.04 * z * 0.1) + drawLine(gridLineY, 0.04);
    grid *= smoothstep(0.0, -0.4, p.y); // Fade near horizon
    vec3 gridColor = hsv2rgb(vec3(hueShift + 0.8, 0.9, 0.8)) * grid;

    // Sweeping Volumetric Concert Lasers
    vec3 laserCol = vec3(0.0);
    float beamCount = 6.0 * laserDensity;
    for(float i = 0.0; i < 8.0; i++) {
        if (i >= beamCount) break;
        float angle = sin(t * 1.5 + i * 1.1) * 1.2;
        vec2 beamDir = vec2(cos(angle), sin(angle));
        vec2 rayOrigin = vec2((i - beamCount*0.5) * 0.3, -0.2);
        vec2 relUV = uv - rayOrigin;
        float dist = abs(relUV.x * beamDir.y - relUV.y * beamDir.x);
        
        float beam = smoothstep(0.08, 0.0, dist) * 0.6 + (0.005 / (dist + 0.001)) * 0.4;
        float laserHue = fract(hueShift + i * 0.12 + t * 0.05);
        laserCol += hsv2rgb(vec3(laserHue, 1.0, 1.0)) * beam * (0.4 / (abs(relUV.y) + 0.5));
    }

    // Central Energy Pulsing Shockwave
    float r = length(uv - vec2(0.0, -0.2));
    float wave = sin(r * 20.0 - t * 8.0);
    wave = smoothstep(0.8, 1.0, wave) * smoothstep(0.8, 0.0, r);
    vec3 waveColor = hsv2rgb(vec3(hueShift + 0.5, 0.8, 1.0)) * wave * 1.2;

    // Composition & Soft Highlight Compression
    vec3 finalColor = (gridColor + laserCol + waveColor) * glowIntensity;
    finalColor = finalColor / (1.0 + finalColor * 0.5); // Soft tonemap against whiteout

    gl_FragColor = vec4(finalColor, 1.0);
}