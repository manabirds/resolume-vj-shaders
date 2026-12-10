/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed mainstage EDM neon tunnel with mirror symmetry and rich volumetric bloom.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(in vec2 p, in float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    // Audio beat reactive pulse
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioBoost = 1.0 + audioBass * 0.8 + beat * 0.4;
    
    // Tunnel polar mapping
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    // Prevent division by zero and maintain camera safety
    float depth = 1.0 / max(r, 0.02);
    
    // Twist and animation forward travel
    float zTime = TIME * speed * 2.0;
    float z = depth * tunnelScale + zTime;
    float currentTwist = sin(z * 0.2 + TIME * 0.5) * twistAmount;
    angle += currentTwist;
    
    // Polar to 2D tunnel plane
    vec2 tunnelUV = vec2(cos(angle), sin(angle)) * (1.0 / depth) * 2.5;
    
    // Repeated neon gates along Z axis
    float gateZ = fract(z * gateDensity) - 0.5;
    float gateIndex = floor(z * gateDensity);
    
    // SDF Hexagonal Frame
    float hexDist = abs(sdHexagon(tunnelUV, 0.6)) - 0.02;
    float gateDist = max(hexDist, abs(gateZ) - 0.08);
    
    // Volumetric Glow Calculation
    float glow = 0.015 / (abs(gateDist) + 0.003);
    glow = pow(glow, 1.2) * glowIntensity * audioBoost;
    
    // Color blending with palette & hueShift
    vec3 baseCol1 = primaryColor.rgb;
    vec3 baseCol2 = secondaryColor.rgb;
    float colorMix = sin(gateIndex * 0.5 + zTime * 0.3) * 0.5 + 0.5;
    vec3 finalColor = mix(baseCol1, baseCol2, colorMix);
    
    // Apply global hue shift
    if (hueShift > 0.001) {
        vec3 hsv = vec3(fract(colorMix + hueShift), 0.85, 1.0);
        finalColor = mix(finalColor, hsv2rgb(hsv), 0.7);
    }
    
    // Core bright line intensity
    float core = smoothstep(0.015, 0.0, abs(gateDist)) * 2.0;
    vec3 col = (finalColor * glow) + vec3(core);
    
    // Fog / Depth attenuation (keep center visually deep)
    col *= smoothstep(0.0, 0.3, r);
    col = clamp(col, 0.0, 1.5);
    
    // High energy highlight compression
    col = vec3(1.0) - exp(-col * 1.2);
    
    gl_FragColor = vec4(col, 1.0);
}
