/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy industrial blast gate and truss framework overlay",
  "CATEGORY": "Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightOrbitSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 }
  ]
}*/

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float mapSDF(vec2 p, float t, float beat) {
    vec2 pAbs = abs(p);
    
    // Outer structural truss pillars
    float pillar = sdBox(pAbs - vec2(1.25, 0.0), vec2(0.18, 1.4));
    
    // Diagonal cross braces
    vec2 diagP = pAbs - vec2(0.9, 0.0);
    float diag = abs(diagP.x * 0.707 + diagP.y * 0.707) - 0.035;
    diag = max(diag, sdBox(pAbs - vec2(0.9, 0.0), vec2(0.3, 0.8)));
    
    // Sliding blast gate slabs modulated by beat & audioBass
    float slide = gateOpening + 0.15 * sin(t * 1.5) + beat * 0.12 + audioBass * 0.15;
    float gateLeft = sdBox(p - vec2(-slide - 0.6, 0.0), vec2(0.55, 0.75));
    float gateRight = sdBox(p - vec2(slide + 0.6, 0.0), vec2(0.55, 0.75));
    float gates = min(gateLeft, gateRight);
    
    // Interlocking hydraulic teeth cuts
    float teethMod = sin((p.y + t * 0.3) * 22.0) * 0.03;
    gates += teethMod;
    
    // Central framing aperture (keep central space breathable for layer blending)
    float centerHole = -(length(p) - (0.35 + beat * 0.08));
    gates = max(gates, centerHole);
    
    return min(min(pillar, diag), gates);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(scale, 0.001);
    
    float t = TIME * speed;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    // SDF Heightfield normal generation
    vec2 eps = vec2(0.004, 0.0);
    float d = mapSDF(uv, t, beat);
    float dX = mapSDF(uv + eps.xy, t, beat) - mapSDF(uv - eps.xy, t, beat);
    float dY = mapSDF(uv + eps.yx, t, beat) - mapSDF(uv - eps.yx, t, beat);
    vec3 norm = normalize(vec3(-dX, -dY, eps.x * 2.0));
    
    // Orbiting 3D light source
    float lt = t * lightOrbitSpeed;
    vec3 lightPos = vec3(cos(lt) * 1.4, sin(lt * 0.8) * 1.0, 0.85);
    vec3 pos3D = vec3(uv, 0.0);
    vec3 lDir = normalize(lightPos - pos3D);
    vec3 vDir = vec3(0.0, 0.0, 1.0);
    vec3 hDir = normalize(lDir + vDir);
    
    // Diffuse & Specular (brushed gunmetal steel)
    float diff = max(dot(norm, lDir), 0.0);
    float spec = pow(max(dot(norm, hDir), 0.0), 32.0) * specularIntensity;
    
    // Inside structural mask vs background
    float isSolid = smoothstep(0.005, -0.005, d);
    vec3 metalCol = vec3(0.12, 0.14, 0.17) * (0.2 + 0.8 * diff) + vec3(0.7, 0.75, 0.8) * spec;
    metalCol += vec3(0.05, 0.08, 0.1) * clamp(norm.y * 0.5 + 0.5, 0.0, 1.0); // subtle ambient rim
    
    // Sharp laser neon edge lines & warning indicators
    float edge = 1.0 - smoothstep(0.0, 0.035, abs(d));
    float outerGlow = exp(-abs(d) * 16.0) * edgeGlow * (0.8 + 0.5 * beat + audioHigh * 0.6);
    vec3 beamCol = laserColor.rgb * (edge * 2.2 + outerGlow);
    
    // Center targeting reticle ticks
    float rad = length(uv);
    float reticle = abs(rad - 0.45) < 0.006 ? 1.0 : 0.0;
    float angleTicks = step(0.92, cos(atan(uv.y, uv.x) * 16.0 - t * 2.0));
    beamCol += laserColor.rgb * reticle * angleTicks * 1.4;
    
    // Composite foreground elements
    vec3 finalRGB = metalCol * isSolid + beamCol;
    
    // Anti-whiteout highlight compression
    finalRGB = finalRGB / (1.0 + finalRGB * 0.25);
    
    // Strict Layer 3 overlay alpha blending rule
    float alpha = clamp(max(finalRGB.r, max(finalRGB.g, finalRGB.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalRGB, alpha);
}