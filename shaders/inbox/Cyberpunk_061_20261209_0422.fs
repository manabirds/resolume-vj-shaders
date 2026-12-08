/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High impact 3D perspective neon hexagon tunnel for mainstage EDM visual loops.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "tunnelScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "gateDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.0, 0.6, 1.0]
    }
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
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Audio dynamic pulse & beat phase
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioPulse = audioBass * 0.4 + audioVolume * 0.2 + beat * 0.3;
    
    // Perspective Camera setup
    float zTime = TIME * speed * 2.0;
    vec2 uv = st / tunnelScale;
    float radius = length(uv);
    float angle = atan(uv.y, uv.x);
    
    // Twist distortion along tunnel
    angle += twist * sin(radius * 3.0 - zTime * 0.5);
    uv = vec2(cos(angle), sin(angle)) * radius;
    
    // Tunnel projection
    float z = 1.0 / max(radius, 0.001);
    vec2 tunnelUV = vec2(angle / 6.2831853 + 0.5, z * gateDensity + zTime);
    
    // Hexagonal geometry tunneling
    vec2 hexP = uv * z;
    float cellZ = floor(tunnelUV.y);
    float fractZ = fract(tunnelUV.y);
    
    // Dynamic rotation per ring
    float rot = cellZ * 0.2 + zTime * 0.1;
    mat2 mRot = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    hexP = mRot * hexP;
    
    // Distance to hex frame
    float hexDist = abs(sdHexagon(hexP, 1.2 + audioPulse * 0.15)) - 0.05;
    float frame = smoothstep(0.08, 0.0, abs(hexDist));
    
    // Volumetric glowing bloom
    float bloom = 0.015 / (abs(hexDist) + 0.015);
    bloom *= smoothstep(0.0, 0.2, fractZ) * smoothstep(1.0, 0.5, fractZ);
    
    // Palette mixing & color shifting
    float colorMix = sin(cellZ * 0.5 + zTime) * 0.5 + 0.5;
    vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
    baseCol = mix(baseCol, hsv2rgb(vec3(hueShift, 0.9, 1.0)), step(0.01, hueShift));
    
    // Laser beams along tunnel edges
    float lasers = pow(max(0.0, sin(angle * 6.0 + zTime * 2.0)), 12.0) * smoothstep(0.1, 0.8, radius);
    vec3 laserCol = mix(secondaryColor.rgb, vec3(1.0), 0.5) * lasers * (1.0 + audioHigh);
    
    // Final accumulation
    vec3 finalColor = baseCol * (frame * 2.0 + bloom * glowIntensity * (1.0 + audioPulse));
    finalColor += laserCol * glowIntensity;
    
    // Fog / Depth fade
    float fog = smoothstep(8.0, 1.0, z);
    finalColor *= fog;
    
    // Crisp contrast tone mapping
    finalColor = pow(finalColor, vec3(0.9));
    
    gl_FragColor = vec4(finalColor, 1.0);
}